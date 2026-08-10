// Field adapters: address a control the way a person does — by its visible label — and interact with
// it the way the component actually needs.
//
// Why not getByLabel(): AntBlazor's FormItem renders the <label> without a `for` that matches the
// inner input, so getByLabel is unreliable across the app. PlanillaModal is worse — its
// <label for="Planilla-desde"> points at a div.ant-picker, which is not fillable at all.
import { expect } from '@playwright/test';
import { TAB } from './modules.mjs';
import { clickPastOverlays } from './overlays.mjs';

/** Matches a field's visible label exactly, tolerating the trailing colon some modals add. */
const labelRe = label => new RegExp(`^\\s*${escapeRe(label)}\\s*:?\\s*$`, 'i');

/** The `.ant-form-item` whose label is exactly `label`, scoped to `root` (a modal or a pane). */
export function formItem(root, label) {
  return root
    .locator('.ant-form-item')
    .filter({ has: root.page().locator('.ant-form-item-label label', { hasText: labelRe(label) }) })
    .first();
}

/**
 * The `[data-numeric-input]` wrapper around the field labelled `label`.
 *
 * It is an ANCESTOR of the form item, not a descendant: NumberInput/PercentageInput wrap BaseInput,
 * and BaseInput is what renders the FormItem —
 *   div[data-numeric-input] > div.base-input > div.ant-form-item > input
 * Looking for it inside formItem() therefore never matched, which cost 15s of swallowed action
 * timeout on every numeric fill (~65 % of the suite's runtime) and left a modal sitting idle
 * on screen. Resolved from `root` and narrowed by the same label, mirroring formItem.
 */
export function numericWrapper(root, label) {
  return root
    .locator('[data-numeric-input]')
    .filter({ has: root.page().locator('.ant-form-item-label label', { hasText: labelRe(label) }) })
    .first();
}

const escapeRe = s => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');

/** Plain text input (BaseInput). */
export async function fillText(root, label, value) {
  const input = formItem(root, label).locator('input').first();
  await expect(input).toBeEnabled();
  await input.fill('');
  await input.fill(value);
  await input.press('Tab');           // commit: several modals recalculate on blur
  return input;
}

/**
 * Numeric input (CurrencyInput / DoubleInput / IntegerInput / PercentageInput).
 *
 * Typed a character at a time rather than filled: inputs.js filters keystrokes and NumberInput
 * sanitises + reformats on blur, and a single fill() can be swallowed before Blazor's ValueChanged
 * round-trip lands. The decimal separator is read off the component's own `data-decimal-sep`
 * (a comma under es-CR), so callers can pass "18500.5" and get the right thing typed.
 */
export async function fillNumber(root, label, value) {
  const item  = formItem(root, label);
  const input = item.locator('input').first();
  await expect(input).toBeEnabled();

  // Explicit short timeout: a miss here is a harness bug, and it must surface as a fast fallback
  // rather than silently spending the whole action budget.
  const sep = await numericWrapper(root, label)
    .getAttribute('data-decimal-sep', { timeout: 1_000 }).catch(() => null);
  const text = sep ? String(value).replace('.', sep) : String(value).replace(/[.,]/g, '');

  await input.click();
  await input.press('Control+a');
  await input.press('Delete');
  await input.pressSequentially(text, { delay: 20 });
  await input.press('Tab');
  return input;
}

/**
 * Cédula input — typed digit by digit, like a person.
 *
 * `fill()` is wrong here: inputs.js filters keystrokes on `[data-cedula-input]` and CedulaInput
 * applies CedulaHelper.FormatCedula as you type, so a one-shot fill of "1-0479-0037" does not end up
 * as a well-formed cédula in the bound model and validation rejects a value that looks correct
 * on screen. Pass either the formatted string or bare digits; the separators are re-derived.
 */
export async function fillCedula(root, value) {
  const digits = String(value).replace(/\D/g, '');
  const input = formItem(root, 'Cédula').locator('input').first();
  await expect(input).toBeEnabled();
  await input.click();
  await input.press('Control+a');
  await input.press('Delete');
  await input.pressSequentially(digits, { delay: 25 });
  await input.press('Tab');
  return input;
}

/** Textarea (Descripción). One per modal, so the label lookup is belt-and-braces. */
export async function fillTextArea(root, value) {
  const ta = root.locator('textarea').first();
  await ta.fill(value);
  await ta.press('Tab');
  return ta;
}

/** AntDesign Select addressed by its label; picks the option whose text matches `option`. */
export async function chooseSelect(root, label, option) {
  const page = root.page();
  await formItem(root, label).locator('.ant-select-selector').first().click();

  const dropdown = page.locator('.ant-select-dropdown:visible').last();
  await expect(dropdown).toBeVisible();

  const item = dropdown.locator('.ant-select-item-option').filter({ hasText: option }).first();
  await expect(item).toBeVisible();
  await item.click();                          // a real click; mousedown does not register selection
  await expect(dropdown).toBeHidden({ timeout: 5_000 }).catch(() => {});
}

/** Pick the first available option of a Select — for "any valid value will do" cases. */
export async function chooseFirstOption(root, label) {
  const page = root.page();
  await formItem(root, label).locator('.ant-select-selector').first().click();
  const dropdown = page.locator('.ant-select-dropdown:visible').last();
  await expect(dropdown).toBeVisible();
  const first = dropdown.locator('.ant-select-item-option').first();
  const text = (await first.innerText()).trim();
  await first.click();
  return text;
}

/**
 * Open a Select and return every option's text, then close it again.
 *
 * For asserting what a dropdown does NOT offer — PresentacionModal narrows Empaque to the
 * fórmula's unit family, and "the wrong choice is absent" is only checkable by listing them.
 */
export async function selectOptions(root, label) {
  const page = root.page();
  const selector = formItem(root, label).locator('.ant-select-selector').first();
  await selector.click();

  const dropdown = page.locator('.ant-select-dropdown:visible').last();
  await expect(dropdown).toBeVisible();
  await expect(dropdown.locator('.ant-select-item-option').first()).toBeVisible();

  const texts = (await dropdown.locator('.ant-select-item-option').allInnerTexts())
    .map(t => t.replace(/\s+/g, ' ').trim());

  // Toggle the dropdown shut by clicking the selector again. NOT Escape: BaseModal leaves
  // AntDesign's default OnCancel wired, so Escape closes the whole modal.
  //
  // Asserted, not swallowed: a dropdown left open is picked up by the next chooseSelect via
  // `.last()`, which then fails on an opaque option-locator timeout several lines away from the
  // actual cause.
  await selector.click();
  await expect(dropdown, `the "${label}" dropdown did not close after toggling it shut`)
    .toBeHidden({ timeout: 5_000 });
  return texts;
}

/**
 * Currently displayed text of a Select, or '' when nothing is selected.
 *
 * Do NOT use this to assert *absence* of a selection: `.innerText()` auto-waits for the element, so
 * on an empty Select it blocks for the whole action timeout before the catch returns ''. Wrapped in
 * a shorter `toPass()` it never yields a value and the assertion times out against working code.
 * Assert absence with `expect(item.locator('.ant-select-selection-item')).toHaveCount(0)` instead.
 */
export async function readSelect(root, label) {
  return (await formItem(root, label).locator('.ant-select-selection-item').first()
    .innerText({ timeout: 1_000 }).catch(() => '')).trim();
}

/** Radio option by its visible label, e.g. "Porcentaje" / "Neto" / "Medio día". */
export async function chooseRadio(root, option) {
  const radio = root.locator('.ant-radio-wrapper').filter({ hasText: option }).first();
  await expect(radio).toBeVisible();
  await radio.click();
}

/** Checkbox by its visible label; `on` makes the call idempotent. */
export async function setCheckbox(root, label, on = true) {
  const wrapper = root.locator('.ant-checkbox-wrapper').filter({ hasText: label }).first();
  await expect(wrapper).toBeVisible();
  const checked = await wrapper.locator('input[type=checkbox]').first().isChecked();
  if (checked !== on) await wrapper.click();
}

/**
 * AntDesign DatePicker. Typing the ISO-ish text and pressing Enter commits through the picker's own
 * parser, which is what fires the bound ValueChanged; clicking panel cells is far more brittle.
 * `value` is a Date or a dd/MM/yyyy string, matching the app's display format.
 */
export async function setDate(picker, value) {
  const text = value instanceof Date
    ? `${String(value.getUTCDate()).padStart(2, '0')}/${String(value.getUTCMonth() + 1).padStart(2, '0')}/${value.getUTCFullYear()}`
    : value;
  const input = picker.locator('input').first();
  await input.click();
  await input.press('Control+a');
  await input.press('Delete');
  await input.pressSequentially(text, { delay: 15 });
  await input.press('Enter');
  await expect(input).toHaveValue(text, { timeout: 5_000 });
}

/** DatePicker inside a modal, addressed by label. */
export function datePicker(root, label) {
  return formItem(root, label).locator('.ant-picker').first();
}

/**
 * Set AM/PM on a Proveedores working-hours picker (De / Hasta), then confirm.
 *
 * These are NOT AntDesign pickers — they are the vendored `TimepickerUI.Blazor.TimePicker` in
 * `src/Filtec.Admin/Components/TimePickerUI/`. An earlier helper here drove `.ant-picker-*` and could
 * never match, so the only test that needed it sat as a `test.fixme` for months.
 *
 * What CAN be driven: the trigger input, the AM/PM buttons and Aceptar are all plain elements carrying
 * Blazor `@onclick`, and `ConfirmAsync` is what invokes `ValueChanged` — so nothing commits until Aceptar.
 * The panel is a `div.tp-ui-modal`, not a native `<dialog>`; it gains `.show` only after the open
 * animation, which is why that is the readiness signal rather than mere visibility.
 *
 * What CANNOT: the hour and minute inputs render `readonly` unless `Editable` is passed (it is not), and
 * the clock face is driven by pointer angle math over `pointer-events:none` tips. Changing the meridiem is
 * enough to invert a range, so no clock dragging is needed — 05:00 PM becomes 05:00 AM with one click.
 */
export async function setMeridiem(page, root, label, ampm) {
  await formItem(root, label).locator('.tp-ui-input').first().click();

  // Both pickers stay mounted once opened, so address the one that is actually open.
  const panel = page.locator('.tp-ui-modal.show');
  await expect(panel).toBeVisible();

  await panel.locator(ampm.toUpperCase() === 'AM' ? '.tp-ui-am' : '.tp-ui-pm').click();
  await panel.locator('.tp-ui-ok-btn').click();
  await expect(panel).toBeHidden({ timeout: 5_000 });
}

/**
 * Add one contact to a Proveedor through the Contactos tab.
 *
 * Four steps that are easy to get subtly wrong, which is why they live here rather than inline: the
 * Contactos tab has to be active before `#Contacto-list-add` exists, the contact form is its own
 * AntDesign `<Modal>` addressed by title (several modals are in the DOM at once), and ContactModal is a
 * BaseModal with the default `AutoReset=false` — so a successful add does NOT close it. The footer swaps to
 * "¿Desea agregar otro?" and waits for Sí/No, and skipping that answer leaves the sub-modal covering the
 * parent's save button.
 *
 * Leaves the parent on the Contactos tab, as the raw sequence did.
 */
export async function addContact(page, modal, { name, phone }) {
  await modal.tab(TAB.contactos);
  await modal.root.locator('#Contacto-list-add').click();

  const contactModal = page.locator('.ant-modal-wrap').filter({
    has: page.locator('.ant-modal-title', { hasText: /Agregar Contacto/i }),
  }).first();
  await expect(contactModal).toBeVisible();

  await fillText(contactModal, 'Nombre', name);
  await fillText(contactModal, 'Teléfono', phone);
  await page.locator('#Contacto-modal-save').click();

  const no = page.locator('#Contacto-modal-no');
  await expect(no).toBeVisible({ timeout: 10_000 });
  await no.click();
  await expect(contactModal).toBeHidden({ timeout: 10_000 });
}

/**
 * Link a supplier through SupplierLinker's picker: Agregar → multi-Select → Agregar.
 *
 * The picker is a raw AntDesign `<Modal>` (not a BaseModal), so it has no #Id-modal-* footer — its
 * OK button is addressed by its "Agregar" text within its own wrap, and its wrap is identified by
 * the title "Seleccionar Proveedores" because SupplierLinker is embedded in several modals at once.
 */
export async function linkSupplier(root, name) {
  const page = root.page();
  await root.locator('#supplier-linker-add').first().click();

  // `:visible` matters. MaterialModal, EmpaqueModal and ProductoModal each embed a SupplierLinker,
  // every one of them owns a picker with this same title, and the panes stay mounted — so a plain
  // .first() can resolve to a hidden picker belonging to a module used earlier in the test.
  const picker = page.locator('.ant-modal-wrap:visible').filter({
    has: page.locator('.ant-modal-title', { hasText: /Seleccionar Proveedores/i }),
  }).first();
  await expect(picker).toBeVisible();

  // The parent modal's wrap can sit above the picker — see clickPastOverlays.
  const selector = picker.locator('.ant-select-selector').first();
  await clickPastOverlays(selector);

  // Pick the dropdown that actually offers this supplier rather than the last visible one: AntDesign
  // leaves earlier dropdowns in the DOM, and a Tipo/Medida select opened moments ago can win .last().
  const dropdown = page.locator('.ant-select-dropdown:visible').filter({
    has: page.locator('.ant-select-item-option', { hasText: name }),
  }).last();
  const option = dropdown.locator('.ant-select-item-option').filter({ hasText: name }).first();
  await expect(option).toBeVisible();
  await option.click();

  // Mode="multiple" keeps the dropdown open after a pick, and it overlays the picker's own footer —
  // so the OK button is unclickable until the dropdown is toggled shut. Not Escape: that would close
  // the picker and discard the selection.
  await clickPastOverlays(selector);
  await expect(dropdown).toBeHidden({ timeout: 5_000 });

  const ok = picker.getByRole('button', { name: /^\s*Agregar\s*$/ }).first();
  await clickPastOverlays(ok);
  await expect(picker).toBeHidden({ timeout: 10_000 });

  // The linker's own table is where the link becomes visible.
  await expect(root.locator('tr.ant-table-row').filter({ hasText: name }).first()).toBeVisible();
}

/** Type a tag into TagSelector and press Enter, as a person adding a label would. */
export async function addTag(root, name) {
  const input = root.locator('.tag-input input, input.tag-input').first();
  await expect(input).toBeVisible();
  await input.fill(name);
  await input.press('Enter');
  await expect(root.locator('.ant-tag').filter({ hasText: name }).first()).toBeVisible();
}

/**
 * Remove a tag chip by clicking its × .
 *
 * The affordance is `<span class="anticon anticon-close">`, NOT the `.ant-tag-close-icon` that
 * AntDesign's React version and its docs use — AntBlazor renders `Tag Closable` differently. The
 * inner <svg> carries pointer-events:none, so the span is the thing to click.
 */
export async function removeTag(root, name) {
  const chip = root.locator('.ant-tag').filter({ hasText: name }).first();
  await expect(chip).toBeVisible();
  await chip.locator('.anticon-close').first().click();
  await expect(root.locator('.ant-tag').filter({ hasText: name })).toHaveCount(0);
}

/** Inline validation state of a field, as the user sees it (red border + error tooltip icon). */
export async function hasFieldError(root, label) {
  const item = formItem(root, label);
  const flagged = await item.locator('.base-input.has-error').count();
  return flagged > 0;
}
