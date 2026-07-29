// Exports — both paths, because the app has two and only one of them is reachable from the UI.
//
//   * Every export button streams bytes through JS interop (exportHelpers.downloadBytes).
//   * ExportController's /api/export/* routes exist but NO component navigates to them, so they are
//     only reachable by typing a URL. Both are covered here: the buttons because that is what users
//     click, the routes because they are a live, authenticated surface.
import { readFileSync } from 'node:fs';
import AdmZip from 'adm-zip';
import * as XLSX from 'xlsx';
import { test, expect, list, BASE, NAME } from '../support/fixtures.mjs';
import { storageStateFor } from '../support/env.mjs';

/** Parse a downloaded workbook and return every cell as trimmed strings, per sheet. */
async function workbook(download) {
  const book = XLSX.read(readFileSync(await download.path()), { type: 'buffer' });
  const text = {};
  for (const name of book.SheetNames) {
    text[name] = XLSX.utils.sheet_to_json(book.Sheets[name], { header: 1 })
      .map(r => (r ?? []).map(c => String(c ?? '').trim()));
  }
  return { book, text, all: Object.values(text).flat(2).join(' | ') };
}

test.describe('the export buttons', () => {
  const cases = [
    ['materiales',     /Materiales\.xlsx$/i,     () => NAME.material.sosa],
    ['empaques',       /Empaques\.xlsx$/i,       () => NAME.packing.bidon],
    ['productos',      /Productos\.xlsx$/i,      () => NAME.product.guantes],
    ['presentaciones', /Presentaciones\.xlsx$/i, () => NAME.presentacion.desengrasante20],
    ['proveedores',    /Proveedores\.xlsx$/i,    () => NAME.supplier.quimicos],
    ['formulas',       /Formulas\.xlsx$/i,       () => NAME.formula.desengrasante],
  ];

  for (const [module, filename, expected] of cases) {
    test(`${module} downloads a workbook containing its own data`, async ({ adminPage: page }) => {
      const page_ = list(page, module);
      await page_.open();

      const download = await page_.export();
      expect(download.suggestedFilename()).toMatch(filename);

      const { book, all } = await workbook(download);
      expect(book.SheetNames.length).toBeGreaterThan(0);
      expect(all).toContain(expected());
    });
  }

  test('Fórmulas also offers Exportar Detalle, which is a zip of one workbook per formula', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    const download = await formulas.export('export-detail');
    expect(download.suggestedFilename()).toMatch(/\.zip$/i);

    const entries = new AdmZip(readFileSync(await download.path())).getEntries().map(e => e.entryName);
    expect(entries.length).toBeGreaterThan(0);
    expect(entries.every(n => /\.xlsx$/i.test(n))).toBe(true);
    // One file per formula, named after it.
    expect(entries.join(' | ')).toContain(NAME.formula.desengrasante);
  });

  test('the header Exportar todo produces one workbook spanning the modules', async ({ adminPage: page }) => {
    const [download] = await Promise.all([
      page.waitForEvent('download', { timeout: 90_000 }),
      page.locator('#global-export').click(),
    ]);
    expect(download.suggestedFilename()).toMatch(/Filtec\.xlsx$/i);

    const { book, all } = await workbook(download);
    // Several sheets, and data from more than one module in the same file.
    expect(book.SheetNames.length).toBeGreaterThan(1);
    expect(all).toContain(NAME.material.sosa);
    expect(all).toContain(NAME.supplier.quimicos);
  });

  test('Search Tags, Empleados and Ausencias have no export button at all', async ({ adminPage: page }) => {
    for (const module of ['etiquetas', 'empleados', 'ausencias']) {
      const page_ = list(page, module);
      await page_.open();
      expect(await page_.availableActions()).not.toContain('export');
    }
  });
});

test.describe('the /api/export routes', () => {
  const routes = [
    ['all',             /Filtec\.xlsx/i,          'xlsx'],
    ['formulas',        /Formulas\.xlsx/i,        'xlsx'],
    ['formulas/detail', /Formulas_Detalle\.zip/i, 'zip'],
    ['products',        /Productos\.xlsx/i,       'xlsx'],
    ['suppliers',       /Proveedores\.xlsx/i,     'xlsx'],
    ['materials',       /Materiales\.xlsx/i,      'xlsx'],
  ];

  for (const [route, filename, kind] of routes) {
    test(`GET /api/export/${route} returns a ${kind} to an authorised caller`, async ({ browser }) => {
      const context = await browser.newContext({ storageState: storageStateFor('admin') });
      try {
        const res = await context.request.get(`${BASE}/api/export/${route}`);
        expect(res.status()).toBe(200);
        expect(res.headers()['content-disposition'] ?? '').toMatch(filename);

        const body = await res.body();
        expect(body.byteLength).toBeGreaterThan(1000);
        // Both xlsx and zip are ZIP containers, so both start with "PK".
        expect(body.subarray(0, 2).toString('latin1')).toBe('PK');

        if (kind === 'zip') {
          const entries = new AdmZip(body).getEntries().map(e => e.entryName);
          expect(entries.some(n => /\.xlsx$/i.test(n))).toBe(true);
        } else {
          expect(XLSX.read(body, { type: 'buffer' }).SheetNames.length).toBeGreaterThan(0);
        }
      } finally {
        await context.close();
      }
    });
  }

  test('there is no route for Empaques, Presentaciones or Planilla', async ({ browser }) => {
    // ExportService can produce all three, but ExportController exposes none of them — those
    // workbooks are only obtainable through the UI buttons.
    const context = await browser.newContext({ storageState: storageStateFor('admin') });
    try {
      for (const route of ['packings', 'presentaciones', 'planilla']) {
        expect((await context.request.get(`${BASE}/api/export/${route}`)).status()).toBe(404);
      }
    } finally {
      await context.close();
    }
  });
});

// Level 2 of the old qa-excel.mjs: the sheets are named what they should be and the header row is
// the contract. Asserting only SheetNames.length > 0 would pass on a workbook full of the wrong data.
test.describe('workbook structure', () => {
  const EXPECTED_SHEETS = {
    materiales:     ['Materiales', 'Materiales Proveedores'],
    productos:      ['Productos', 'Productos Proveedores'],
    empaques:       ['Empaques', 'Empaques Proveedores'],
    proveedores:    ['Proveedores'],
    formulas:       ['Fórmulas'],
    presentaciones: ['Presentaciones'],
  };

  for (const [module, sheets] of Object.entries(EXPECTED_SHEETS)) {
    test(`${module} exports exactly the sheets it should`, async ({ adminPage: page }) => {
      const page_ = list(page, module);
      await page_.open();

      const { book } = await workbook(await page_.export());
      expect(book.SheetNames).toEqual(sheets);
    });
  }

  test('the Fórmulas sheet has its documented header row', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    const { text } = await workbook(await formulas.export());
    expect(text['Fórmulas'][0]).toEqual(['Nombre', 'Cantidad', 'Unidad', 'Costo', 'Descripción']);
  });

  test('the Productos sheet leads with Codigo and ends with Proveedores', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const { text } = await workbook(await productos.export());
    expect(text['Productos'][0]).toEqual([
      'Codigo', 'Nombre', 'Presentación', 'Precio Unitario', 'Precio Bruto',
      'Precio de venta', 'Proveedores',
    ]);
  });

  test('Exportar todo spans every module sheet in one workbook', async ({ adminPage: page }) => {
    const [download] = await Promise.all([
      page.waitForEvent('download', { timeout: 90_000 }),
      page.locator('#global-export').click(),
    ]);

    const { book } = await workbook(download);
    for (const name of ['Productos', 'Materiales', 'Proveedores', 'Fórmulas', 'Empaques']) {
      expect(book.SheetNames, `Filtec.xlsx is missing the ${name} sheet`).toContain(name);
    }
  });

  test('Exportar Detalle names one sheet per fórmula after that fórmula', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    const zip = new AdmZip(readFileSync(await (await formulas.export('export-detail')).path()));
    const entry = zip.getEntries().find(e => e.entryName.includes(NAME.formula.desengrasante));
    expect(entry, 'the zip should hold a workbook named after the fórmula').toBeTruthy();

    // Each per-fórmula workbook is its ingredient list, so the sheet carries the fórmula's name.
    const book = XLSX.read(entry.getData(), { type: 'buffer' });
    expect(book.SheetNames).toContain(NAME.formula.desengrasante);
    const rows = XLSX.utils.sheet_to_json(book.Sheets[NAME.formula.desengrasante], { header: 1 });
    expect(rows[0].map(c => String(c).trim())).toEqual(['Nombre', 'Cantidad', 'Unidad']);
  });
});
