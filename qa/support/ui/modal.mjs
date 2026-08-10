// Modal page object.
//
// Always scoped by the modal's *title*, never by id alone. `Discount`, `Contacto` and `Ingrediente`
// are NOT module-scoped (DiscountTable is used by Productos, Presentaciones and Fórmulas, all
// emitting #Discount-list-add), and BaseTable panes stay mounted while AntDesign portals modals to
// <body> — so an id-only selector can match a node in a different, still-mounted modal.
import { expect, test } from '@playwright/test';
import { clearOrphanOverlays, expectClickable, expectModalClosed } from './overlays.mjs';
import * as F from './fields.mjs';

export class Modal {
  /**
   * @param page  Playwright page
   * @param title RegExp/string matching `.ant-modal-title`
   * @param id    BaseModal `Id`, used for the footer buttons (#{id}-modal-save etc.)
   */
  constructor(page, title, id) {
    this.page = page;
    this.title = title;
    this.id = id;
    this.root = page.locator('.ant-modal-wrap').filter({
      has: page.locator('.ant-modal-title', { hasText: title }),
    }).first();
  }

  async waitOpen() {
    await expect(this.root).toBeVisible({ timeout: 15_000 });
    await expect(this.root.locator('.ant-modal-title').first()).toBeVisible();
    this._openedAt = Date.now();
    return this;
  }

  /**
   * Record how long this modal was on screen, for the timing reporter.
   *
   * A modal's lifetime spans many Playwright steps, so it is the one duration steps cannot show —
   * and it is the one a person actually watches. Annotated rather than logged so the reporter can
   * aggregate it per modal title. Never throws: instrumentation must not be able to fail a test.
   */
  _recordOpenDuration() {
    if (!this._openedAt) return;
    const elapsed = Date.now() - this._openedAt;
    this._openedAt = null;
    try {
      const label = typeof this.title === 'string' ? this.title : String(this.title);
      test.info().annotations.push({ type: 'modal-open', description: `${label} ${elapsed}ms` });
    } catch {
      // outside a running test (or a Playwright build without test.info) — nothing to record
    }
  }

  heading() { return this.root.locator('.ant-modal-title').first(); }

  // ── fields ────────────────────────────────────────────────────────────────────────────────────
  text(label, value)      { return F.fillText(this.root, label, value); }
  cedula(value)           { return F.fillCedula(this.root, value); }
  number(label, value)    { return F.fillNumber(this.root, label, value); }
  description(value)      { return F.fillTextArea(this.root, value); }
  select(label, option)   { return F.chooseSelect(this.root, label, option); }
  selectFirst(label)      { return F.chooseFirstOption(this.root, label); }
  selectOptions(label)    { return F.selectOptions(this.root, label); }
  readSelect(label)       { return F.readSelect(this.root, label); }
  radio(option)           { return F.chooseRadio(this.root, option); }
  checkbox(label, on)     { return F.setCheckbox(this.root, label, on); }
  datePicker(label)       { return F.datePicker(this.root, label); }
  setDate(label, value)   { return F.setDate(F.datePicker(this.root, label), value); }
  addTag(name)            { return F.addTag(this.root, name); }
  removeTag(name)         { return F.removeTag(this.root, name); }
  fieldHasError(label)    { return F.hasFieldError(this.root, label); }

  /** Current value of a labelled input, for round-trip / persistence assertions. */
  value(label) { return F.formItem(this.root, label).locator('input').first().inputValue(); }

  /**
   * Fill several labelled text/number fields at once, in the order given.
   *
   * The numeric probe goes through F.numericWrapper because the wrapper is an ANCESTOR of the form
   * item. Looking inside the form item always counted 0, so every numeric field here was typed with
   * fillText — the strategy fillNumber's own doc comment says is wrong for these inputs.
   */
  async fill(values) {
    for (const [label, value] of Object.entries(values)) {
      const numeric = await F.numericWrapper(this.root, label).count();
      if (numeric) await this.number(label, value);
      else await this.text(label, String(value));
    }
  }

  // ── tabs ──────────────────────────────────────────────────────────────────────────────────────
  /** Open a tab by its visible label and return the active tab pane. */
  async tab(label) {
    const tab = this.root.locator('.ant-tabs-tab').filter({ hasText: label }).first();
    await expect(tab).toBeVisible();
    await tab.click();
    const pane = this.root.locator('.ant-tabs-tabpane-active').first();
    await expect(pane).toBeVisible();
    return pane;
  }

  // ── footer ────────────────────────────────────────────────────────────────────────────────────
  saveButton()   { return this.page.locator(`#${this.id}-modal-save`); }
  discardButton(){ return this.page.locator(`#${this.id}-modal-discard-confirm`); }
  cancelButton() { return this.page.locator(`#${this.id}-modal-cancel`); }
  closeButton()  { return this.page.locator(`#${this.id}-modal-close`); }

  /** Save and wait for the success toast. Update closes the modal; add keeps it open by design. */
  async save({ expectSuccess = true } = {}) {
    await expectClickable(this.saveButton());
    await this.saveButton().click();
    if (expectSuccess) {
      await expect(this.page.locator('.ant-message-notice').first()).toBeVisible({ timeout: 15_000 });
    }
  }

  /** Save an *edit* and wait for the modal to actually go away. */
  async saveAndClose() {
    await this.save();
    await expectModalClosed(this.page, this.title);
    this._recordOpenDuration();
    await clearOrphanOverlays(this.page);
  }

  /**
   * Save an *add* and answer the "¿Desea agregar otro?" prompt (BaseModal.razor:92-97).
   * `another: true` keeps the modal open with a cleared form; false closes it.
   */
  async saveAndAnswer(another = false) {
    await this.save();
    const btn = this.page.locator(`#${this.id}-modal-${another ? 'si' : 'no'}`);
    await expectClickable(btn);
    await btn.click();
    if (!another) {
      await expectModalClosed(this.page, this.title);
      this._recordOpenDuration();
      await clearOrphanOverlays(this.page);
    }
  }

  /**
   * Attempt a save that must be rejected; returns the validation messages shown.
   *
   * Dismisses any notification still on screen first. Validation errors use Duration = 0 (never
   * auto-dismiss) with a single fixed Key ("modal-validation-error", Helpers/NotificationHelper.cs),
   * so a second call would otherwise read the PREVIOUS notice's text before it is replaced — which
   * makes an assertion about the new errors silently check the old ones.
   */
  async saveExpectingErrors() {
    await this.dismissNotifications();

    await expectClickable(this.saveButton());
    await this.saveButton().click();

    const notice = this.page.locator('.ant-notification-notice').first();
    await expect(notice).toBeVisible({ timeout: 10_000 });
    return (await notice.innerText()).split('\n').map(s => s.trim()).filter(Boolean);
  }

  /** Close every open notification and wait for them to actually go. */
  async dismissNotifications() {
    const notices = this.page.locator('.ant-notification-notice');
    for (let i = await notices.count(); i > 0; i--) {
      await notices.first().locator('.ant-notification-notice-close').first()
        .click({ timeout: 2_000 }).catch(() => {});
    }
    await expect(notices).toHaveCount(0, { timeout: 10_000 });
  }

  async cancel({ discardChanges = true } = {}) {
    await expectClickable(this.cancelButton());
    await this.cancelButton().click();
    if (discardChanges) await this.confirmDiscardIfAsked();
    await expectModalClosed(this.page, this.title);
    this._recordOpenDuration();
    await clearOrphanOverlays(this.page);
  }

  async close() {
    await expectClickable(this.closeButton());
    await this.closeButton().click();
    await this.confirmDiscardIfAsked();
    await expectModalClosed(this.page, this.title);
    this._recordOpenDuration();
    await clearOrphanOverlays(this.page);
  }

  /**
   * Answer "Descartar" on the unsaved-changes prompt, when there is one.
   *
   * Cancelar only asks when the form differs from how it opened, so most callers never see this. Both
   * outcomes are legitimate, which rules out a plain probe: sampling `isVisible()` once loses the race
   * whenever Blazor has not rendered the prompt yet, and the modal then never closes. So wait for
   * whichever of the two actually happens.
   */
  async confirmDiscardIfAsked() {
    const discard = this.discardButton();

    let asked = false;
    await expect(async () => {
      asked = await discard.isVisible().catch(() => false);
      expect(asked || !await this.root.isVisible().catch(() => false)).toBe(true);
    }).toPass({ timeout: 10_000 });

    if (!asked) return false;

    await expectClickable(discard);
    await discard.click();
    return true;
  }

  /** Press Cancelar, then decline to discard — the modal must stay open with the edits intact. */
  async cancelKeepingChanges() {
    await expectClickable(this.cancelButton());
    await this.cancelButton().click();

    const keep = this.page.locator(`#${this.id}-modal-discard-cancel`);
    await expectClickable(keep);
    await keep.click();
    await expect(this.root).toBeVisible();
  }

  /** Dismiss via the × in the corner — the only exit from a read-only modal besides Cerrar. */
  async dismiss() {
    await this.root.locator('.ant-modal-close').first().click();
    // The × routes through the same HandleCancel as the Cancelar button, so it asks too.
    await this.confirmDiscardIfAsked();
    await expectModalClosed(this.page, this.title);
    this._recordOpenDuration();
    await clearOrphanOverlays(this.page);
  }
}
