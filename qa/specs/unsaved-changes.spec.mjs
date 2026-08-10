// The unsaved-changes guard — Cancelar asks before throwing work away, but only when there is work.
//
// `ModalBase.IsDirty()` compares a serialised fingerprint of `DirtyState()` against a baseline taken
// when the modal opened. The interesting half is the negative case: several modals recompute prices and
// restamp timestamps *after* opening, so a naive fingerprint would report every untouched record as
// edited and put a prompt in front of every single Cancelar. The "no prompt" specs below are what keep
// that honest, and they are the ones to look at first if the guard starts feeling noisy.
import { test, expect, list, NAME, fields } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

const DISCARD = id => `#${id}-modal-discard-confirm`;

test.describe('an untouched form closes without asking', () => {
  // One per modal that recomputes something on open — these are the false-positive candidates.
  for (const [module, name, id] of [
    ['materiales',     NAME.material.sosa,                  'Materiales'],
    ['formulas',       NAME.formula.abrasivo,               'Formulas'],
    ['productos',      NAME.product.guantes,                'Productos'],
    ['presentaciones', NAME.presentacion.desengrasante20,   'Presentaciones'],
    ['proveedores',    NAME.supplier.quimicos,              'Proveedores'],
  ]) {
    test(`${module} — opened and cancelled straight away`, async ({ adminPage: page }) => {
      const items = list(page, module);
      await items.open();

      const modal = await items.edit(name);
      // No edit at all. If a recomputed field leaked into DirtyState this is where it shows up.
      await expect(page.locator(DISCARD(id))).toBeHidden();

      await modal.cancel();
      await expect(items.row(name)).toBeVisible();
    });
  }
});

test.describe('an edited form asks first', () => {
  test('Descartar throws the edit away and closes', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.edit(NAME.material.sosa);
    await modal.text('Nombre', 'QA Sosa Editada Sin Guardar');

    await modal.cancelButton().click();
    const discard = page.locator(DISCARD('Materiales'));
    await expect(discard).toBeVisible();
    await discard.click();

    await expect(modal.root).toBeHidden({ timeout: 10_000 });
    // The name was never saved, so the original row is still the one listed.
    await expect(materiales.row(NAME.material.sosa)).toBeVisible();
    await expect(materiales.rows().filter({ hasText: 'QA Sosa Editada Sin Guardar' })).toHaveCount(0);
  });

  test('Seguir editando keeps the modal open with the edit intact', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.edit(NAME.material.sosa);
    await modal.text('Nombre', 'QA Sosa Conservada');

    await modal.cancelKeepingChanges();

    // Still open, and the typed value survived the prompt.
    await expect(modal.root).toBeVisible();
    expect(await modal.value('Nombre')).toBe('QA Sosa Conservada');

    // Leave nothing behind.
    await modal.cancel();
    await expect(materiales.row(NAME.material.sosa)).toBeVisible();
  });

  test('editing only a child row still counts as unsaved work', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    // The parent form is untouched here — the change is entirely inside the contacts grid, which is why
    // ProveedorModal has to include _contacts in DirtyState.
    const modal = await proveedores.edit(NAME.supplier.quimicos, /Actualizar Proveedor/i);
    const contactos = await modal.tab(TAB.contactos);

    const row = contactos.locator('tr.ant-table-row').filter({ hasText: 'Rodrigo Alfaro' }).first();
    await row.locator('td').first().evaluate(el => el.click());
    await modal.root.locator('#Contacto-list-edit').click();

    const contact = page.locator('.ant-modal-wrap:visible').filter({
      has: page.locator('.ant-modal-title', { hasText: /Actualizar Contacto/i }),
    }).first();
    await expect(contact).toBeVisible();
    await fields.fillText(contact, 'Teléfono', '2222-9999');
    await page.locator('#Contacto-modal-save').click();
    await expect(contact).toBeHidden({ timeout: 10_000 });

    await modal.cancelButton().click();
    await expect(page.locator(DISCARD('Proveedores'))).toBeVisible();
    await page.locator(DISCARD('Proveedores')).click();
    await expect(modal.root).toBeHidden({ timeout: 10_000 });
  });
});
