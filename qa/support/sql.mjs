// The SQL Server counterpart of seed.mjs: wipes Filtec_QA and re-inserts the same dataset.
//
// buildDataset() is consumed unchanged, so the dataset stays the single source of truth for both
// backends and the fixed GUIDs every spec relies on are identical either way. The mapping from those
// JSON-shaped objects to relational rows lives here and nowhere else.
//
// Unlike the JSON path, TIMING IS NOT LOAD-BEARING here — the Dapper handlers query live rather than
// reading a file once in a singleton constructor, so seeding a running app would be visible to it.
// global-setup still seeds before starting, because one code path for both backends beats a
// micro-optimisation.
//
// Connections are opened and closed per operation rather than pooled for the process lifetime. A pool
// left open keeps a socket alive and can stop a Playwright worker from exiting; these calls are
// infrequent enough that the handshake cost does not matter.
import sql from 'mssql';
import { SQL_CONFIG } from './env.mjs';
import { buildDataset } from './dataset.mjs';

/** Run `fn` against a fresh connection, always closing it. */
async function withConnection(fn) {
  const pool = new sql.ConnectionPool(SQL_CONFIG);
  await pool.connect();
  try {
    return await fn(pool);
  } finally {
    await pool.close();
  }
}

// ── converters ───────────────────────────────────────────────────────────────────────────────────
const dt = v => (v == null ? null : new Date(v));

/** 'HH:mm:ss' -> a Date carrying only that time, which is what the driver wants for TIME. */
function toTime(v) {
  const [h, m, s] = String(v).split(':').map(Number);
  return new Date(Date.UTC(1970, 0, 1, h, m, s || 0));
}

/** A TIME column comes back as a Date; the dataset and the JSON files use 'HH:mm:ss'. */
function fromTime(v) {
  if (v == null) return null;
  const d = new Date(v);
  const p = n => String(n).padStart(2, '0');
  return `${p(d.getUTCHours())}:${p(d.getUTCMinutes())}:${p(d.getUTCSeconds())}`;
}

const iso = v => (v == null ? null : new Date(v).toISOString());

// ── schema ───────────────────────────────────────────────────────────────────────────────────────
// Column types, mirroring SQL/SqlQuery.sql. One generic insert is driven off this, so adding a column
// means editing one line here rather than another hand-rolled INSERT.
const ID = sql.UniqueIdentifier;
const STAMPS = { CreateDateTime: sql.DateTime2, UpdateDateTime: sql.DateTime2 };

const SCHEMA = {
  SearchTags: { Id: ID, Name: sql.NVarChar(255), ...STAMPS },

  Suppliers: {
    Id: ID, Name: sql.NVarChar(255),
    StartWorkingHours: sql.Time, EndWorkingHours: sql.Time,
    DaysOfWeek: sql.NVarChar(255), Description: sql.NVarChar(3000), ...STAMPS,
  },
  Suppliers_Contact: {
    SupplierId: ID, Name: sql.NVarChar(255), Email: sql.NVarChar(255), Phone: sql.NVarChar(20), ...STAMPS,
  },
  Suppliers_SearchTags: { SupplierId: ID, SearchTagId: ID },

  Materials: {
    Id: ID, Name: sql.NVarChar(255), UnitOf: sql.VarChar(10), UnitSymbol: sql.VarChar(10),
    Amount: sql.Float, Price: sql.Float, ...STAMPS,
  },
  Materials_Suppliers: { MaterialId: ID, SupplierId: ID },
  Materials_SearchTags: { MaterialId: ID, SearchTagId: ID },

  Packings: {
    Id: ID, Name: sql.NVarChar(255), Description: sql.NVarChar(3000),
    UnitOf: sql.NVarChar(50), UnitSymbol: sql.NVarChar(50),
    Capacidad: sql.Float, Price: sql.Float, ...STAMPS,
  },
  Packings_Suppliers: { PackingId: ID, SupplierId: ID },
  Packings_SearchTags: { PackingId: ID, SearchTagId: ID },

  Formulas: {
    Id: ID, Name: sql.NVarChar(255), Description: sql.NVarChar(3000),
    Amount: sql.Float, UnitSymbol: sql.VarChar(10), UnitOf: sql.VarChar(10),
    Cost: sql.Float, ...STAMPS,
  },
  // UnitSymbol is NVARCHAR(50) here but VARCHAR(10) on Formulas — the schema declares the same
  // concept three different ways (doc/archive/30-code-improvements.md).
  Formulas_Materials: {
    MaterialId: ID, FormulaId: ID, UnitSymbol: sql.NVarChar(50), Amount: sql.Float, Round: sql.Int,
  },
  Formulas_SearchTags: { FormulaId: ID, SearchTagId: ID },

  Products: {
    Id: ID, Name: sql.NVarChar(255), Description: sql.NVarChar(3000),
    Round: sql.Int, Revenue: sql.Float, IsProfitPercentage: sql.Bit,
    Amount: sql.Float, Tax: sql.Float,
    UnitSymbol: sql.VarChar(10), UnitOf: sql.VarChar(10), GrossPrice: sql.Float, ...STAMPS,
  },
  Products_Suppliers: { ProductId: ID, SupplierId: ID },
  Products_Discounts: { ProductId: ID, FromQuantity: sql.Int, ToQuantity: sql.Int, Discount: sql.Float },
  Products_SearchTags: { ProductId: ID, SearchTagId: ID },

  Presentaciones: {
    Id: ID, Name: sql.NVarChar(255), Description: sql.NVarChar(3000),
    FormulaId: ID, PackingId: ID,
    Revenue: sql.Float, IsProfitPercentage: sql.Bit, Tax: sql.Float, Round: sql.Int, ...STAMPS,
  },
  Presentaciones_Discounts: {
    PresentacionId: ID, FromQuantity: sql.Int, ToQuantity: sql.Int, Discount: sql.Float,
  },
  Presentaciones_SearchTags: { PresentacionId: ID, SearchTagId: ID },

  // No Name column — the full name is derived from the three parts. readTable() synthesizes it back.
  Employees: {
    Id: ID, FirstName: sql.NVarChar(100), LastName: sql.NVarChar(100), SecondLastName: sql.NVarChar(100),
    Salary: sql.Decimal(18, 2), IsActive: sql.Bit, ReducedCcss: sql.Bit,
    Cedula: sql.NVarChar(20), Celular: sql.NVarChar(20),
    HireDate: sql.DateTime2, ExitDate: sql.DateTime2, ...STAMPS,
  },
  UserAccounts: {
    Id: ID, UserName: sql.NVarChar(100), EmployeeId: ID,
    Password: sql.NVarChar(50), Access: sql.Int, ...STAMPS,
  },
  // Date is DATE, not DATETIME2, and carries no Name column.
  Ausencias: { Id: ID, EmployeeId: ID, Days: sql.Decimal(18, 2), Date: sql.Date, ...STAMPS },
};

/**
 * Delete order: every child before its parent.
 * Presentaciones must go before Formulas and Packings; UserAccounts and Ausencias before Employees.
 */
const DELETE_ORDER = [
  'Materials_SearchTags', 'Materials_Suppliers',
  'Suppliers_SearchTags', 'Suppliers_Contact',
  'Formulas_SearchTags', 'Formulas_Materials',
  'Products_SearchTags', 'Products_Suppliers', 'Products_Discounts',
  'Packings_SearchTags', 'Packings_Suppliers',
  'Presentaciones_SearchTags', 'Presentaciones_Discounts',
  'Presentaciones',
  'Products', 'Formulas', 'Packings', 'Materials', 'Suppliers', 'SearchTags',
  'UserAccounts', 'Ausencias', 'Employees',
];

// ── writing ──────────────────────────────────────────────────────────────────────────────────────
async function insertRow(pool, table, row) {
  const schema = SCHEMA[table];
  const cols = Object.keys(schema).filter(c => row[c] !== undefined);
  const req = pool.request();
  for (const c of cols) req.input(c, schema[c], row[c]);
  await req.query(
    `INSERT INTO ${table} (${cols.join(', ')}) VALUES (${cols.map(c => `@${c}`).join(', ')});`,
  );
}

const insertAll = (pool, table, rows) => Promise.all(rows.map(r => insertRow(pool, table, r)));

/** Link rows for one parent: [{ParentCol, SearchTagId}, …] */
const tagLinks = (parentCol, id, tagIds = []) =>
  tagIds.map(t => ({ [parentCol]: id, SearchTagId: t }));

const supplierLinks = (parentCol, id, supplierIds = []) =>
  supplierIds.map(s => ({ [parentCol]: id, SupplierId: s }));

/** DELETE every table. TRUNCATE is not usable — the link tables are referenced by foreign keys. */
export async function resetDatabase() {
  return withConnection(async pool => {
    for (const table of DELETE_ORDER) await pool.request().query(`DELETE FROM ${table};`);
  });
}

/** Insert the dataset, parents before children. */
export async function insertDataset(data) {
  return withConnection(async pool => {
    const stamps = r => ({ CreateDateTime: dt(r.CreateDateTime), UpdateDateTime: dt(r.UpdateDateTime) });

    await insertAll(pool, 'SearchTags', data.searchtags.map(t => ({ Id: t.Id, Name: t.Name, ...stamps(t) })));

    await insertAll(pool, 'Suppliers', data.suppliers.map(s => ({
      Id: s.Id, Name: s.Name,
      StartWorkingHours: toTime(s.StartWorkingHours), EndWorkingHours: toTime(s.EndWorkingHours),
      DaysOfWeek: s.DaysOfWeek, Description: s.Description ?? null, ...stamps(s),
    })));
    for (const s of data.suppliers) {
      await insertAll(pool, 'Suppliers_Contact', (s.SupplierContact ?? []).map(c => ({
        SupplierId: s.Id, Name: c.Name, Email: c.Email ?? null, Phone: c.Phone ?? null, ...stamps(s),
      })));
      await insertAll(pool, 'Suppliers_SearchTags', tagLinks('SupplierId', s.Id, s.SearchTagsIds));
    }

    await insertAll(pool, 'Materials', data.materiales.map(m => ({
      Id: m.Id, Name: m.Name, UnitOf: m.UnitOf, UnitSymbol: m.UnitSymbol,
      Amount: m.Amount, Price: m.Price, ...stamps(m),
    })));
    for (const m of data.materiales) {
      await insertAll(pool, 'Materials_Suppliers', supplierLinks('MaterialId', m.Id, m.Suppliers));
      await insertAll(pool, 'Materials_SearchTags', tagLinks('MaterialId', m.Id, m.SearchTagsIds));
    }

    await insertAll(pool, 'Packings', data.empaques.map(p => ({
      Id: p.Id, Name: p.Name, Description: p.Description ?? null,
      UnitOf: p.UnitOf, UnitSymbol: p.UnitSymbol, Capacidad: p.Capacidad, Price: p.Price, ...stamps(p),
    })));
    for (const p of data.empaques) {
      await insertAll(pool, 'Packings_Suppliers', supplierLinks('PackingId', p.Id, p.Suppliers));
      await insertAll(pool, 'Packings_SearchTags', tagLinks('PackingId', p.Id, p.SearchTagsIds));
    }

    await insertAll(pool, 'Formulas', data.formulas.map(f => ({
      Id: f.Id, Name: f.Name, Description: f.Description ?? null,
      Amount: f.Amount, UnitSymbol: f.UnitSymbol, UnitOf: f.UnitOf, Cost: f.Cost ?? 0, ...stamps(f),
    })));
    for (const f of data.formulas) {
      await insertAll(pool, 'Formulas_Materials', (f.Materials ?? []).map(m => ({
        FormulaId: f.Id, MaterialId: m.MaterialId,
        UnitSymbol: m.UnitSymbol, Amount: m.Amount, Round: m.Round ?? null,
      })));
      await insertAll(pool, 'Formulas_SearchTags', tagLinks('FormulaId', f.Id, f.SearchTagsIds));
    }

    await insertAll(pool, 'Products', data.productos.map(p => ({
      Id: p.Id, Name: p.Name, Description: p.Description ?? null,
      Round: p.Round, Revenue: p.Revenue, IsProfitPercentage: p.IsProfitPercentage,
      Amount: p.Amount, Tax: p.Tax, UnitSymbol: p.UnitSymbol, UnitOf: p.UnitOf,
      GrossPrice: p.GrossPrice, ...stamps(p),
    })));
    for (const p of data.productos) {
      await insertAll(pool, 'Products_Suppliers', supplierLinks('ProductId', p.Id, p.Suppliers));
      await insertAll(pool, 'Products_SearchTags', tagLinks('ProductId', p.Id, p.SearchTagsIds));
      await insertAll(pool, 'Products_Discounts', (p.Discounts ?? []).map(d => ({
        ProductId: p.Id, FromQuantity: d.FromQuantity, ToQuantity: d.ToQuantity ?? null, Discount: d.Discount,
      })));
    }

    await insertAll(pool, 'Presentaciones', data.presentaciones.map(p => ({
      Id: p.Id, Name: p.Name, Description: p.Description ?? null,
      FormulaId: p.FormulaId, PackingId: p.PackingId,
      Revenue: p.Revenue, IsProfitPercentage: p.IsProfitPercentage,
      Tax: p.Tax, Round: p.Round, ...stamps(p),
    })));
    for (const p of data.presentaciones) {
      await insertAll(pool, 'Presentaciones_SearchTags', tagLinks('PresentacionId', p.Id, p.SearchTagsIds));
      await insertAll(pool, 'Presentaciones_Discounts', (p.Discounts ?? []).map(d => ({
        PresentacionId: p.Id, FromQuantity: d.FromQuantity, ToQuantity: d.ToQuantity ?? null, Discount: d.Discount,
      })));
    }

    // Name is dropped deliberately — Employees has no such column.
    await insertAll(pool, 'Employees', data.empleados.map(e => ({
      Id: e.Id, FirstName: e.FirstName, LastName: e.LastName, SecondLastName: e.SecondLastName,
      Salary: e.Salary, IsActive: e.IsActive, ReducedCcss: e.ReducedCcss,
      Cedula: e.Cedula ?? null, Celular: e.Celular ?? null,
      HireDate: dt(e.HireDate), ExitDate: dt(e.ExitDate), ...stamps(e),
    })));

    await insertAll(pool, 'UserAccounts', data.useraccounts.map(u => ({
      Id: u.Id, UserName: u.UserName, EmployeeId: u.EmployeeId,
      Password: u.Password, Access: u.Access, ...stamps(u),
    })));

    // Name is dropped here too; Ausencias has no Name column.
    await insertAll(pool, 'Ausencias', data.ausencias.map(a => ({
      Id: a.Id, EmployeeId: a.EmployeeId, Days: a.Days, Date: dt(a.Date), ...stamps(a),
    })));
  });
}

/** Wipe and reseed Filtec_QA, returning the dataset so callers can assert against it. */
export async function seedSqlDatabase(today = new Date()) {
  const data = buildDataset(today);
  await resetDatabase();
  await insertDataset(data);
  return data;
}

// ── reading ──────────────────────────────────────────────────────────────────────────────────────
// readTable(key) returns rows shaped like the JSON persisted form, so the assertions written against
// the JSON backend keep working unchanged. That is the whole point: the specs must not have to know
// which backend is live.

const q = async (pool, text) => (await pool.request().query(text)).recordset;

// Every read is explicitly ordered. A heap with no ORDER BY returns rows in whatever order the access
// path happens to produce, so without this readTable would be nondeterministic and specs would flake.
// Note this makes the harness stricter than the app: the Dapper handlers select the child tables with
// no ORDER BY of their own (e.g. ProductsHandler.cs:22), so the app itself can render discount tiers
// out of order on SQL where the JSON backend preserved insertion order. Tracked as a real finding —
// ordering it here keeps the storage assertions meaningful instead of masking it, because the UI specs
// still read the rendered order.

/** Group child rows by their parent id, projecting each with `pick`. */
function groupBy(rows, key, pick) {
  const out = new Map();
  for (const r of rows) {
    const k = String(r[key]).toLowerCase();
    if (!out.has(k)) out.set(k, []);
    out.get(k).push(pick(r));
  }
  return out;
}

const at = (map, id) => map.get(String(id).toLowerCase()) ?? [];
const withStamps = r => ({ CreateDateTime: iso(r.CreateDateTime), UpdateDateTime: iso(r.UpdateDateTime) });
const tagIdOf = r => r.SearchTagId;

const READERS = {
  async searchtags(pool) {
    return (await q(pool, 'SELECT * FROM SearchTags ORDER BY Name')).map(r => ({
      Id: r.Id, Name: r.Name, ...withStamps(r),
    }));
  },

  async suppliers(pool) {
    const [rows, contacts, tags] = await Promise.all([
      q(pool, 'SELECT * FROM Suppliers ORDER BY Name'),
      q(pool, 'SELECT * FROM Suppliers_Contact ORDER BY SupplierId, Name'),
      q(pool, 'SELECT * FROM Suppliers_SearchTags ORDER BY SupplierId, SearchTagId'),
    ]);
    const byContact = groupBy(contacts, 'SupplierId', c => ({
      SupplierId: c.SupplierId, Name: c.Name, Phone: c.Phone ?? '', Email: c.Email ?? '',
    }));
    const byTag = groupBy(tags, 'SupplierId', tagIdOf);
    return rows.map(r => ({
      Id: r.Id, Name: r.Name, Description: r.Description ?? '',
      StartWorkingHours: fromTime(r.StartWorkingHours), EndWorkingHours: fromTime(r.EndWorkingHours),
      DaysOfWeek: r.DaysOfWeek,
      SupplierContact: at(byContact, r.Id), SearchTagsIds: at(byTag, r.Id), ...withStamps(r),
    }));
  },

  async materiales(pool) {
    const [rows, sups, tags] = await Promise.all([
      q(pool, 'SELECT * FROM Materials ORDER BY Name'),
      q(pool, 'SELECT * FROM Materials_Suppliers ORDER BY MaterialId, SupplierId'),
      q(pool, 'SELECT * FROM Materials_SearchTags ORDER BY MaterialId, SearchTagId'),
    ]);
    const bySup = groupBy(sups, 'MaterialId', s => s.SupplierId);
    const byTag = groupBy(tags, 'MaterialId', tagIdOf);
    return rows.map(r => ({
      Id: r.Id, Name: r.Name, UnitOf: r.UnitOf, UnitSymbol: r.UnitSymbol,
      Amount: r.Amount, Price: r.Price,
      Suppliers: at(bySup, r.Id), SearchTagsIds: at(byTag, r.Id), ...withStamps(r),
    }));
  },

  async empaques(pool) {
    const [rows, sups, tags] = await Promise.all([
      q(pool, 'SELECT * FROM Packings ORDER BY Name'),
      q(pool, 'SELECT * FROM Packings_Suppliers ORDER BY PackingId, SupplierId'),
      q(pool, 'SELECT * FROM Packings_SearchTags ORDER BY PackingId, SearchTagId'),
    ]);
    const bySup = groupBy(sups, 'PackingId', s => s.SupplierId);
    const byTag = groupBy(tags, 'PackingId', tagIdOf);
    return rows.map(r => ({
      Id: r.Id, Name: r.Name, Description: r.Description ?? '',
      UnitOf: r.UnitOf, UnitSymbol: r.UnitSymbol, Capacidad: r.Capacidad, Price: r.Price,
      Suppliers: at(bySup, r.Id), SearchTagsIds: at(byTag, r.Id), ...withStamps(r),
    }));
  },

  async formulas(pool) {
    const [rows, mats, tags] = await Promise.all([
      q(pool, 'SELECT * FROM Formulas ORDER BY Name'),
      q(pool, 'SELECT * FROM Formulas_Materials ORDER BY FormulaId, MaterialId'),
      q(pool, 'SELECT * FROM Formulas_SearchTags ORDER BY FormulaId, SearchTagId'),
    ]);
    const byMat = groupBy(mats, 'FormulaId', m => ({
      MaterialId: m.MaterialId, UnitSymbol: m.UnitSymbol, Amount: m.Amount, Round: m.Round,
    }));
    const byTag = groupBy(tags, 'FormulaId', tagIdOf);
    return rows.map(r => ({
      Id: r.Id, Name: r.Name, Description: r.Description ?? '',
      Amount: r.Amount, UnitOf: r.UnitOf, UnitSymbol: r.UnitSymbol, Cost: r.Cost,
      Materials: at(byMat, r.Id), SearchTagsIds: at(byTag, r.Id), ...withStamps(r),
    }));
  },

  async productos(pool) {
    const [rows, sups, discs, tags] = await Promise.all([
      q(pool, 'SELECT * FROM Products ORDER BY Name'),
      q(pool, 'SELECT * FROM Products_Suppliers ORDER BY ProductId, SupplierId'),
      q(pool, 'SELECT * FROM Products_Discounts ORDER BY ProductId, FromQuantity'),
      q(pool, 'SELECT * FROM Products_SearchTags ORDER BY ProductId, SearchTagId'),
    ]);
    const bySup = groupBy(sups, 'ProductId', s => s.SupplierId);
    const byDisc = groupBy(discs, 'ProductId', d => ({
      FromQuantity: d.FromQuantity, ToQuantity: d.ToQuantity, Discount: d.Discount,
    }));
    const byTag = groupBy(tags, 'ProductId', tagIdOf);
    return rows.map(r => ({
      Id: r.Id, Name: r.Name, Description: r.Description ?? '',
      GrossPrice: r.GrossPrice, Revenue: r.Revenue, IsProfitPercentage: r.IsProfitPercentage,
      Tax: r.Tax, Round: r.Round, Amount: r.Amount, UnitOf: r.UnitOf, UnitSymbol: r.UnitSymbol,
      Discounts: at(byDisc, r.Id), Suppliers: at(bySup, r.Id), SearchTagsIds: at(byTag, r.Id),
      ...withStamps(r),
    }));
  },

  async presentaciones(pool) {
    const [rows, discs, tags] = await Promise.all([
      q(pool, 'SELECT * FROM Presentaciones ORDER BY Name'),
      q(pool, 'SELECT * FROM Presentaciones_Discounts ORDER BY PresentacionId, FromQuantity'),
      q(pool, 'SELECT * FROM Presentaciones_SearchTags ORDER BY PresentacionId, SearchTagId'),
    ]);
    const byDisc = groupBy(discs, 'PresentacionId', d => ({
      FromQuantity: d.FromQuantity, ToQuantity: d.ToQuantity, Discount: d.Discount,
    }));
    const byTag = groupBy(tags, 'PresentacionId', tagIdOf);
    return rows.map(r => ({
      Id: r.Id, Name: r.Name, Description: r.Description ?? '',
      FormulaId: r.FormulaId, PackingId: r.PackingId,
      Revenue: r.Revenue, IsProfitPercentage: r.IsProfitPercentage, Tax: r.Tax, Round: r.Round,
      Discounts: at(byDisc, r.Id), SearchTagsIds: at(byTag, r.Id), ...withStamps(r),
    }));
  },

  async empleados(pool) {
    // Name is synthesized: there is no Name column, but empleados.spec.mjs matches on the full name.
    return (await q(pool, 'SELECT * FROM Employees ORDER BY FirstName, LastName')).map(r => ({
      Id: r.Id,
      Name: `${r.FirstName} ${r.LastName} ${r.SecondLastName}`,
      FirstName: r.FirstName, LastName: r.LastName, SecondLastName: r.SecondLastName,
      Salary: Number(r.Salary), Cedula: r.Cedula, Celular: r.Celular,
      HireDate: iso(r.HireDate), ExitDate: iso(r.ExitDate),
      IsActive: r.IsActive, ReducedCcss: r.ReducedCcss, ...withStamps(r),
    }));
  },

  async useraccounts(pool) {
    return (await q(pool, 'SELECT * FROM UserAccounts ORDER BY UserName')).map(r => ({
      Id: r.Id, Name: r.UserName, UserName: r.UserName,
      EmployeeId: r.EmployeeId, Password: r.Password, Access: r.Access, ...withStamps(r),
    }));
  },

  async ausencias(pool) {
    return (await q(pool, 'SELECT * FROM Ausencias ORDER BY EmployeeId, Date')).map(r => ({
      Id: r.Id, Name: '', EmployeeId: r.EmployeeId,
      Days: Number(r.Days), Date: iso(r.Date), ...withStamps(r),
    }));
  },
};

/** Read back what the app persisted, in the JSON backend's shape. */
export async function readSqlTable(key) {
  const reader = READERS[key];
  if (!reader) throw new Error(`readSqlTable: no reader for '${key}'`);
  return withConnection(reader);
}
