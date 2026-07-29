// The QA dataset, as plain objects matching the JSON handlers' persisted shape.
//
// Written straight to the JSON files rather than clicked into existence through the UI. The old
// seed.mjs drove 7 entities through modals in 578 lines; a broken seed took 5 specs down with it.
//
// Rules this dataset follows, all of them load-bearing for the specs:
//   * Fixed GUIDs, so a spec can reference an entity without first looking up its id.
//   * Realistic Spanish domain values — the app is an es-CR chemical/packaging costing tool, and
//     tests that type "test123" never catch culture or formatting bugs.
//   * Every referential-integrity branch has BOTH sides present: something in use (delete must be
//     refused) and something unused (delete must succeed). See UNUSED_* below.
//   * Absence dates are computed from today so the Planilla fortnight defaults always cover them.

// ── ids ──────────────────────────────────────────────────────────────────────────────────────────
export const ID = {
  tag: {
    limpieza:   '11110000-0000-4000-8000-000000000001',
    industrial: '11110000-0000-4000-8000-000000000002',
    granel:     '11110000-0000-4000-8000-000000000003',
  },
  supplier: {
    quimicos:      '22220000-0000-4000-8000-000000000001',
    envases:       '22220000-0000-4000-8000-000000000002',
    distribuidora: '22220000-0000-4000-8000-000000000003',
  },
  material: {
    sosa:       '33330000-0000-4000-8000-000000000001',
    cloro:      '33330000-0000-4000-8000-000000000002',
    detergente: '33330000-0000-4000-8000-000000000003',
    unused:     '33330000-0000-4000-8000-000000000009',
  },
  packing: {
    bidon:   '44440000-0000-4000-8000-000000000001',
    saco:    '44440000-0000-4000-8000-000000000002',
    garrafa: '44440000-0000-4000-8000-000000000003',
    unused:  '44440000-0000-4000-8000-000000000009',
  },
  formula: {
    desengrasante: '55550000-0000-4000-8000-000000000001',
    multiuso:      '55550000-0000-4000-8000-000000000002',
    abrasivo:      '55550000-0000-4000-8000-000000000003',
    unused:        '55550000-0000-4000-8000-000000000009',
  },
  product: {
    guantes:      '66660000-0000-4000-8000-000000000001',
    sinDescuento: '66660000-0000-4000-8000-000000000002',
  },
  presentacion: {
    desengrasante20: '77770000-0000-4000-8000-000000000001',
    mixta:           '77770000-0000-4000-8000-000000000002',
  },
  employee: {
    admin:    '88880000-0000-4000-8000-000000000001',
    editor:   '88880000-0000-4000-8000-000000000002',
    viewer:   '88880000-0000-4000-8000-000000000003',
    catalogo: '88880000-0000-4000-8000-000000000004',
    marta:    '88880000-0000-4000-8000-000000000005',
    rafael:   '88880000-0000-4000-8000-000000000006',
  },
  account: {
    admin:    '99990000-0000-4000-8000-000000000001',
    editor:   '99990000-0000-4000-8000-000000000002',
    viewer:   '99990000-0000-4000-8000-000000000003',
    catalogo: '99990000-0000-4000-8000-000000000004',
  },
  ausencia: {
    martaFull: 'aaaa0000-0000-4000-8000-000000000001',
    martaHalf: 'aaaa0000-0000-4000-8000-000000000002',
  },
};

// ── names, so specs never hard-code a string that the dataset owns ───────────────────────────────
export const NAME = {
  tag:      { limpieza: 'Limpieza', industrial: 'Industrial', granel: 'Granel' },
  supplier: { quimicos: 'Químicos del Valle', envases: 'Envases Tico', distribuidora: 'Distribuidora Poás' },
  material: { sosa: 'Sosa Cáustica', cloro: 'Cloro Concentrado', detergente: 'Detergente Base', unused: 'Material Sin Uso' },
  // garrafa is Volume like bidon, so a spec can swap packings without crossing unit families.
  packing:  { bidon: 'Bidón 20 L', saco: 'Saco 25 KG', garrafa: 'Garrafa 5 L', unused: 'Empaque Sin Uso' },
  // abrasivo is the only Mass fórmula that no spec deletes — the unit-family tests need a stable
  // one on the other side of the mass/volume divide. Do not delete it from a test.
  formula:  {
    desengrasante: 'Desengrasante Industrial', multiuso: 'Limpiador Multiuso',
    abrasivo: 'Jabón Abrasivo en Polvo', unused: 'Fórmula Sin Uso',
  },
  product:  { guantes: 'Guantes Nitrilo Talla M', sinDescuento: 'Producto Sin Descuentos' },
  presentacion: { desengrasante20: 'Desengrasante 20 L', mixta: 'Presentación Heredada Mixta' },
  employee: {
    admin: 'Alberto Núñez Rojas', editor: 'Elena Castro Vega',
    viewer: 'Vicente Ramírez Solís', catalogo: 'Carla Jiménez Mora',
    marta: 'Marta Delgado Pérez', rafael: 'Rafael Ortiz Núñez',
  },
};

/** Entities deliberately left unreferenced so "delete is allowed" has something to delete. */
export const UNUSED = {
  material: NAME.material.unused,
  packing:  NAME.packing.unused,
  formula:  NAME.formula.unused,
};

/** Entities deliberately referenced so "delete is refused" has something to refuse. */
export const IN_USE = {
  material: NAME.material.sosa,          // ingredient of two formulas
  packing:  NAME.packing.bidon,          // packing of Desengrasante 20 L
  formula:  NAME.formula.desengrasante,  // formula of Desengrasante 20 L
  supplier: NAME.supplier.quimicos,      // supplier of three materials
};

export const ROLES = {
  admin:    { user: 'qa_admin',    password: 'qa_admin',    access: 1, level: 'Admin' },
  editor:   { user: 'qa_editor',   password: 'qa_editor',   access: 2, level: 'Editor' },
  viewer:   { user: 'qa_viewer',   password: 'qa_viewer',   access: 3, level: 'Viewer' },
  catalogo: { user: 'qa_catalogo', password: 'qa_catalogo', access: 4, level: 'Catalogo' },
};

const STAMP = '2026-01-15T08:00:00.0000000Z';
const iso = d => `${d.toISOString().slice(0, 10)}T00:00:00Z`;

/**
 * The current payroll fortnight, matching PlanillaModal's defaults (1st–15th or 16th–month end).
 * Absences are placed inside it so the Planilla export picks them up without the spec having to
 * re-pick dates, and so the suite does not rot as the calendar moves.
 */
export function currentFortnight(today = new Date()) {
  const y = today.getFullYear(), m = today.getMonth();
  const firstHalf = today.getDate() <= 15;
  return {
    from: new Date(Date.UTC(y, m, firstHalf ? 1 : 16)),
    to:   firstHalf ? new Date(Date.UTC(y, m, 15)) : new Date(Date.UTC(y, m + 1, 0)),
  };
}

const base = (id, name) => ({ Id: id, Name: name, CreateDateTime: STAMP, UpdateDateTime: STAMP });
const contact = (supplierId, name, phone, email = '') => ({ SupplierId: supplierId, Name: name, Phone: phone, Email: email });

export function buildDataset(today = new Date()) {
  const { from, to } = currentFortnight(today);
  // Two absences inside the fortnight: one full day, one half day. Offsets keep them clear of the
  // boundaries so an off-by-one in CountDays cannot accidentally pass.
  const absFull = new Date(from.getTime() + 3 * 86_400_000);
  const absHalf = new Date(from.getTime() + 5 * 86_400_000);

  const searchtags = [
    base(ID.tag.limpieza,   NAME.tag.limpieza),
    base(ID.tag.industrial, NAME.tag.industrial),
    base(ID.tag.granel,     NAME.tag.granel),
  ];

  const suppliers = [
    {
      ...base(ID.supplier.quimicos, NAME.supplier.quimicos),
      Description: 'Proveedor principal de químicos industriales.',
      StartWorkingHours: '07:00:00', EndWorkingHours: '16:00:00',
      DaysOfWeek: 'Monday,Tuesday,Wednesday,Thursday,Friday',
      SupplierContact: [
        contact(ID.supplier.quimicos, 'Rodrigo Alfaro', '2233-4455', 'ventas@quimicosdelvalle.cr'),
        contact(ID.supplier.quimicos, 'Sofía Bermúdez', '8877-6655'),
      ],
      SearchTagsIds: [ID.tag.industrial],
    },
    {
      ...base(ID.supplier.envases, NAME.supplier.envases),
      Description: 'Envases plásticos y sacos.',
      StartWorkingHours: '08:00:00', EndWorkingHours: '17:00:00',
      DaysOfWeek: 'Monday,Tuesday,Wednesday,Thursday,Friday,Saturday',
      SupplierContact: [contact(ID.supplier.envases, 'Kattia Solano', '2244-1100', 'pedidos@envasestico.cr')],
      SearchTagsIds: [ID.tag.granel],
    },
    {
      ...base(ID.supplier.distribuidora, NAME.supplier.distribuidora),
      Description: '',
      StartWorkingHours: '09:00:00', EndWorkingHours: '15:00:00',
      DaysOfWeek: 'Tuesday,Thursday',
      SupplierContact: [contact(ID.supplier.distribuidora, 'Gerardo Poás', '2455-8899')],
      SearchTagsIds: [],
    },
  ];

  const materiales = [
    {
      ...base(ID.material.sosa, NAME.material.sosa),
      UnitOf: 'Mass', UnitSymbol: 'KG', Amount: 25, Price: 18500,
      Suppliers: [ID.supplier.quimicos],
      SearchTagsIds: [ID.tag.industrial, ID.tag.limpieza],
    },
    {
      ...base(ID.material.cloro, NAME.material.cloro),
      UnitOf: 'Volume', UnitSymbol: 'L', Amount: 20, Price: 9200,
      Suppliers: [ID.supplier.quimicos],
      SearchTagsIds: [ID.tag.limpieza],
    },
    {
      ...base(ID.material.detergente, NAME.material.detergente),
      UnitOf: 'Mass', UnitSymbol: 'KG', Amount: 50, Price: 41000,
      Suppliers: [ID.supplier.quimicos, ID.supplier.distribuidora],
      SearchTagsIds: [ID.tag.limpieza],
    },
    {
      ...base(ID.material.unused, NAME.material.unused),
      UnitOf: 'Mass', UnitSymbol: 'KG', Amount: 1, Price: 1000,
      Suppliers: [ID.supplier.distribuidora],
      SearchTagsIds: [],
    },
  ];

  const empaques = [
    {
      ...base(ID.packing.bidon, NAME.packing.bidon),
      UnitOf: 'Volume', UnitSymbol: 'L', Capacidad: 20, Price: 2500,
      Description: 'Bidón plástico con tapa de rosca.',
      Suppliers: [ID.supplier.envases], SearchTagsIds: [ID.tag.granel],
    },
    {
      ...base(ID.packing.saco, NAME.packing.saco),
      UnitOf: 'Mass', UnitSymbol: 'KG', Capacidad: 25, Price: 800,
      Description: '', Suppliers: [ID.supplier.envases], SearchTagsIds: [ID.tag.granel],
    },
    {
      ...base(ID.packing.garrafa, NAME.packing.garrafa),
      UnitOf: 'Volume', UnitSymbol: 'L', Capacidad: 5, Price: 1200,
      Description: '', Suppliers: [ID.supplier.envases], SearchTagsIds: [],
    },
    {
      ...base(ID.packing.unused, NAME.packing.unused),
      UnitOf: 'Mass', UnitSymbol: 'KG', Capacidad: 5, Price: 300,
      Description: '', Suppliers: [ID.supplier.envases], SearchTagsIds: [],
    },
  ];

  const formulas = [
    {
      ...base(ID.formula.desengrasante, NAME.formula.desengrasante),
      Description: 'Desengrasante para piso industrial.',
      // Volume/L so it can be costed into the Bidón 20 L packing: ConverterService picks the
      // converter from the FORMULA's UnitOf, and mass<->volume conversion is impossible (no density
      // field exists), so a cross-family pairing silently costs the formula at 0.
      // Ingredient units are independent of this, so the KG ingredients below still convert.
      Amount: 200, UnitOf: 'Volume', UnitSymbol: 'L', Cost: 0,
      Materials: [
        { MaterialId: ID.material.sosa,       UnitSymbol: 'KG', Amount: 10, Round: 2 },
        { MaterialId: ID.material.detergente, UnitSymbol: 'KG', Amount: 5,  Round: 2 },
      ],
      SearchTagsIds: [ID.tag.industrial],
    },
    {
      ...base(ID.formula.multiuso, NAME.formula.multiuso),
      Description: 'Limpiador multiuso diluido.',
      Amount: 200, UnitOf: 'Volume', UnitSymbol: 'L', Cost: 0,
      Materials: [{ MaterialId: ID.material.cloro, UnitSymbol: 'L', Amount: 15, Round: 2 }],
      SearchTagsIds: [ID.tag.limpieza],
    },
    {
      ...base(ID.formula.abrasivo, NAME.formula.abrasivo),
      Description: 'Fórmula en masa, para probar el filtrado de empaques por familia de unidad.',
      Amount: 50, UnitOf: 'Mass', UnitSymbol: 'KG', Cost: 0,
      Materials: [{ MaterialId: ID.material.sosa, UnitSymbol: 'KG', Amount: 5, Round: 2 }],
      SearchTagsIds: [ID.tag.industrial],
    },
    {
      ...base(ID.formula.unused, NAME.formula.unused),
      Description: 'No usada por ninguna presentación — existe para probar el borrado permitido.',
      Amount: 10, UnitOf: 'Mass', UnitSymbol: 'KG', Cost: 0,
      Materials: [{ MaterialId: ID.material.sosa, UnitSymbol: 'KG', Amount: 1, Round: 2 }],
      SearchTagsIds: [],
    },
  ];

  const productos = [
    {
      ...base(ID.product.guantes, NAME.product.guantes),
      Description: 'Caja de 100 unidades.',
      GrossPrice: 3500, Revenue: 0.25, IsProfitPercentage: true,
      Tax: 0.13, Round: 2, Amount: 100, UnitOf: 'Units', UnitSymbol: 'UNIT',
      Discounts: [
        { FromQuantity: 1,  ToQuantity: 10,   Discount: 0 },
        { FromQuantity: 11, ToQuantity: 50,   Discount: 0.05 },
        { FromQuantity: 51, ToQuantity: null, Discount: 0.1 },
      ],
      Suppliers: [ID.supplier.distribuidora],
      SearchTagsIds: [ID.tag.industrial],
    },
    {
      ...base(ID.product.sinDescuento, NAME.product.sinDescuento),
      Description: '',
      GrossPrice: 1200, Revenue: 500, IsProfitPercentage: false,
      Tax: 0, Round: 0, Amount: 1, UnitOf: 'Units', UnitSymbol: 'UNIT',
      Discounts: [],
      Suppliers: [ID.supplier.distribuidora],
      SearchTagsIds: [],
    },
  ];

  const presentaciones = [
    {
      ...base(ID.presentacion.desengrasante20, NAME.presentacion.desengrasante20),
      Description: 'Desengrasante industrial en bidón de 20 L.',
      Revenue: 0.3, IsProfitPercentage: true, Tax: 0.13, Round: 2,
      Discounts: [{ FromQuantity: 1, ToQuantity: null, Discount: 0 }],
      FormulaId: ID.formula.desengrasante,
      PackingId: ID.packing.bidon,
      SearchTagsIds: [ID.tag.industrial],
    },
    // Deliberately invalid: a Volume/L fórmula in a Mass/KG empaque. PresentacionModal no longer
    // lets this be created, but rows saved before the unit-family filter existed still hold it, and
    // the modal has to handle them without silently rewriting the packing. Its Costo Fórmula is
    // meaningless by construction — do not assert prices on this row.
    {
      ...base(ID.presentacion.mixta, NAME.presentacion.mixta),
      Description: 'Par incompatible heredado — Volume/L en un empaque Mass/KG.',
      Revenue: 0.3, IsProfitPercentage: true, Tax: 0.13, Round: 2,
      Discounts: [],
      FormulaId: ID.formula.multiuso,   // Volume / L
      PackingId: ID.packing.saco,       // Mass / KG
      SearchTagsIds: [],
    },
  ];

  const employee = (id, full, first, last, second, salary, cedula, celular, opts = {}) => ({
    ...base(id, full),
    FirstName: first, LastName: last, SecondLastName: second,
    Salary: salary, Cedula: cedula, Celular: celular,
    HireDate: opts.hireDate ?? '2022-02-01T00:00:00Z',
    ExitDate: opts.exitDate ?? null,
    IsActive: opts.isActive ?? true,
    ReducedCcss: opts.reducedCcss ?? false,
  });

  const empleados = [
    employee(ID.employee.admin,    NAME.employee.admin,    'Alberto', 'Núñez',   'Rojas', 1_450_000, '1-0788-0455', '8811-2233'),
    employee(ID.employee.editor,   NAME.employee.editor,   'Elena',   'Castro',  'Vega',    980_000, '2-0655-0311', '8822-3344'),
    employee(ID.employee.viewer,   NAME.employee.viewer,   'Vicente', 'Ramírez', 'Solís',   720_000, '3-0499-0122', '8833-4455'),
    employee(ID.employee.catalogo, NAME.employee.catalogo, 'Carla',   'Jiménez', 'Mora',    650_000, '1-0912-0788', '8844-5566'),
    // No account. Carries the absences, so the Planilla row has a non-zero AbsenceDays.
    employee(ID.employee.marta,    NAME.employee.marta,    'Marta',   'Delgado', 'Pérez',   830_000, '1-1005-0233', '8855-6677',
             { reducedCcss: true }),
    // Inactive with an exit date — exercises PlanillaCalculator's hire/exit clamping.
    employee(ID.employee.rafael,   NAME.employee.rafael,   'Rafael',  'Ortiz',   'Núñez',   540_000, '5-0233-0900', '8866-7788',
             { isActive: false, exitDate: iso(new Date(from.getTime() + 6 * 86_400_000)) }),
  ];

  const useraccounts = Object.entries(ROLES).map(([key, r]) => ({
    ...base(ID.account[key], r.user),
    EmployeeId: ID.employee[key],
    UserName: r.user,
    Password: r.password,   // plaintext — an explicit product decision (UserAccount.cs:18-23)
    Access: r.access,
  }));

  const ausencias = [
    { ...base(ID.ausencia.martaFull, ''), EmployeeId: ID.employee.marta, Days: 1,   Date: iso(absFull) },
    { ...base(ID.ausencia.martaHalf, ''), EmployeeId: ID.employee.marta, Days: 0.5, Date: iso(absHalf) },
  ];

  return {
    searchtags, suppliers, materiales, empaques, formulas,
    productos, presentaciones, empleados, useraccounts, ausencias,
  };
}
