// List page object — one per module.
//
// Everything is scoped to `.module-pane.module-active`, because MainLayout keeps every pane mounted
// (MainLayout.razor:151-157) and an unscoped table selector would match a hidden module's rows.
import { expect } from '@playwright/test';
import { MODULES } from './modules.mjs';
import { Modal } from './modal.mjs';
import { clearOrphanOverlays, expectClickable } from './overlays.mjs';

export class ListPage {
  constructor(page, moduleKey) {
    const mod = MODULES[moduleKey];
    if (!mod) throw new Error(`Unknown module "${moduleKey}"`);
    this.page = page;
    this.module = mod;
    this.pane = page.locator('.module-pane.module-active');
  }

  // ── navigation ────────────────────────────────────────────────────────────────────────────────
  /**
   * Reach the module through the menu, as a person would — not by URL. Navigation is faked with
   * history.pushState (nav.js), so a URL visit would reload the whole circuit instead.
   */
  async open() {
    await clearOrphanOverlays(this.page);

    // Already here? A person does not click the menu entry for the page they are looking at, and
    // clicking a submenu title that is already open would just toggle it shut.
    if (await this.isActive()) return this;

    const label = new RegExp(`^\\s*${this.module.label}\\s*$`);

    if (this.module.group) {
      const title = this.page
        .locator('.app-nav-menu [data-submenu-key]', { hasText: this.module.group })
        .first();
      await expect(title).toBeVisible();

      // AntDesign renders the submenu into a body-level popup that animates in and closes itself
      // after a pick (AutoCloseDropdown). Clicking the title is a *toggle*, so a stale "is it open?"
      // read can shut a popup that was mid-animation. Retry the whole open-then-pick until the entry
      // actually takes the click, instead of trying to reason about the animation state.
      const popup = this.page.locator('.ant-menu-submenu-popup')
        .filter({ has: this.page.locator('.ant-menu-item', { hasText: label }) })
        .first();
      const item = popup.locator('.ant-menu-item').filter({ hasText: label }).first();

      await expect(async () => {
        if (!await item.isVisible().catch(() => false)) {
          await title.click();
        }
        await item.click({ timeout: 2_000 });
      }).toPass({ timeout: 25_000 });
    } else {
      const item = this.page.locator('.app-nav-menu .ant-menu-item')
        .filter({ hasText: label }).first();
      await expect(item).toBeVisible();
      await item.click();
    }

    await this.expectLoaded();
    return this;
  }

  /** Is this module the one currently on screen? */
  async isActive() {
    return await this.heading().isVisible().catch(() => false);
  }

  /** The module is on screen and its table has finished its skeleton and settled. */
  async expectLoaded() {
    await expect(this.heading()).toBeVisible({ timeout: 20_000 });
    await expect(this.pane.locator('.ant-skeleton')).toHaveCount(0, { timeout: 30_000 });
    await this.waitForTableStable();
  }

  /**
   * Start the quiet-window clock now, before the action that triggers a reload.
   *
   * Without this, waitForTableStable can be satisfied by the calm that exists *before* the update
   * begins: no mutation has happened yet, so the last-activity timestamp is already old and the wait
   * returns instantly against pre-reload DOM. Arming resets the clock so at least one quiet window
   * must elapse after the click, extending automatically while rows are still changing.
   */
  async armTableWatch() {
    await this.page.evaluate(() => {
      const state = (window.__qaTableWatch ||= {});
      state.last = performance.now();
    });
  }

  /**
   * Wait until the table body stops changing.
   *
   * Absence of a loading skeleton is NOT a usable signal here: the JSON backend is synchronous
   * (Task.FromResult), so `_loading` flips true and false inside one event handler and no skeleton
   * ever renders. A check for "no skeleton" therefore passes instantly and lets an assertion read
   * the DOM from before the re-render arrived over SignalR — which is how a stale row order looked
   * convincingly like the app editing the wrong record.
   *
   * Watching for a quiet window on the tbody is generic (no per-module knowledge, no fixed sleep)
   * and is what replaced the old suite's 628 waitForTimeout calls.
   */
  async waitForTableStable(quietMs = 350, timeout = 20_000) {
    await this.page.waitForFunction(
      ({ quiet }) => {
        const body = document.querySelector('.module-pane.module-active .ant-table-tbody');
        if (!body) return false;

        const state = (window.__qaTableWatch ||= {});
        if (state.node !== body) {
          state.node = body;
          state.last = performance.now();
          state.observer?.disconnect();
          state.observer = new MutationObserver(() => { state.last = performance.now(); });
          state.observer.observe(body, { childList: true, subtree: true, characterData: true });
          return false;
        }
        return performance.now() - state.last >= quiet;
      },
      { quiet: quietMs },
      { timeout, polling: 100 },
    );
  }

  heading() {
    return this.page.getByRole('heading', { name: this.module.label, exact: true });
  }

  // ── reading the table (what a person does before touching anything) ───────────────────────────
  rows() { return this.pane.locator('.ant-table-tbody tr.ant-table-row'); }

  row(name) { return this.rows().filter({ hasText: name }).first(); }

  /** Visible column headers, in order. */
  async headers() {
    const ths = this.pane.locator('.ant-table-thead th');
    return (await ths.allInnerTexts()).map(s => s.trim()).filter(Boolean);
  }

  /** All values of one column, by header name — used for sort assertions. */
  async column(header) {
    const headers = await this.headers();
    const idx = headers.findIndex(h => h === header);
    if (idx < 0) throw new Error(`Column "${header}" not found in [${headers.join(', ')}]`);
    const cells = this.pane.locator(`.ant-table-tbody tr.ant-table-row td:nth-child(${idx + 1})`);
    return (await cells.allInnerTexts()).map(s => s.trim());
  }

  /** One cell of a named row. */
  async cell(name, header) {
    const headers = await this.headers();
    const idx = headers.findIndex(h => h === header);
    if (idx < 0) throw new Error(`Column "${header}" not found in [${headers.join(', ')}]`);
    return (await this.row(name).locator('td').nth(idx).innerText()).trim();
  }

  // ── selection ─────────────────────────────────────────────────────────────────────────────────
  /**
   * Select a row idempotently.
   *
   * Rows TOGGLE on click (BaseTable.razor:290-298) and some lists pre-select the first row, so a
   * blind click can DESELECT and leave Borrar disabled. Dispatching the click on the cell also
   * bypasses hit-testing, which a stray AntDesign overlay would otherwise intercept.
   */
  async select(name) {
    const row = this.row(name);
    await expect(row).toBeVisible();
    for (let attempt = 0; attempt < 3; attempt++) {
      if (await this.isSelected(name)) return row;
      await clearOrphanOverlays(this.page);
      await row.locator('td').first().evaluate(el => el.click());
      await expect(async () => expect(await this.isSelected(name)).toBe(true)).toPass({ timeout: 3_000 })
        .catch(() => {});
    }
    expect(await this.isSelected(name), `row "${name}" could not be selected`).toBe(true);
    return row;
  }

  async isSelected(name) {
    return (await this.row(name).getAttribute('class') ?? '').includes('row-selected');
  }

  async deselect(name) {
    if (!await this.isSelected(name)) return;
    await clearOrphanOverlays(this.page);
    // Retry: the click is a toggle handled over SignalR, so a single dispatch can land before the
    // previous selection round-trip has settled and be coalesced away.
    await expect(async () => {
      if (await this.isSelected(name)) {
        await this.row(name).locator('td').first().evaluate(el => el.click());
      }
      expect(await this.isSelected(name)).toBe(false);
    }).toPass({ timeout: 10_000 });
  }

  // ── toolbar ───────────────────────────────────────────────────────────────────────────────────
  button(action) { return this.page.locator(`#${this.module.tableId}-list-${action}`); }

  /** Open the create modal. */
  async new(title) {
    await expectClickable(this.button('add'));
    await this.button('add').click();
    return new Modal(this.page, title ?? /Agregar/i, this.module.modalId).waitOpen();
  }

  /** Select a row and open its edit modal via the toolbar. */
  async edit(name, title) {
    await this.select(name);
    await expectClickable(this.button('edit'));
    await this.button('edit').click();
    return new Modal(this.page, title ?? /Actualizar/i, this.module.modalId).waitOpen();
  }

  /** Open the edit modal by double-clicking the row — BaseTable.razor:304-314 wires this. */
  async editByDoubleClick(name, title) {
    const row = await this.select(name);
    await row.locator('td').first().dblclick();
    return new Modal(this.page, title ?? /Actualizar/i, this.module.modalId).waitOpen();
  }

  /** Select a row and open the read-only view modal (the Ver button). */
  async view(name, title) {
    await this.select(name);
    await expectClickable(this.button('view'));
    await this.button('view').click();
    return new Modal(this.page, title ?? /Detalle/i, this.module.modalId).waitOpen();
  }

  // ── delete ────────────────────────────────────────────────────────────────────────────────────
  /** Open the delete confirmation and return its message text. */
  async askDelete(name) {
    await this.select(name);
    await expectClickable(this.button('delete'));
    await this.button('delete').click();
    // `:visible` matters. Every module's confirm dialog carries the same title, panes stay mounted
    // across the fake navigation, and AntDesign leaves a content-less .ant-modal-wrap behind — so a
    // plain .first() can resolve to a hidden dialog belonging to a module visited earlier in the
    // test, and then waits forever for it to become visible.
    const confirm = this.page.locator('.ant-modal-wrap:visible').filter({
      has: this.page.locator('.ant-modal-title', { hasText: /Confirmar eliminación/i }),
    }).first();
    await expect(confirm).toBeVisible();
    await expectClickable(this.button('delete-confirm'));
    return (await confirm.locator('.confirm-message').first().innerText()).trim();
  }

  /** Confirm a pending delete. */
  async confirmDelete() {
    await this.button('delete-confirm').evaluate(b => b.click());
  }

  /** Back out of a pending delete. */
  async cancelDelete() {
    await this.button('delete-cancel').evaluate(b => b.click());
    await clearOrphanOverlays(this.page);
  }

  /** Delete a row and assert it disappears. */
  async delete(name) {
    await this.askDelete(name);
    await this.confirmDelete();
    await expect(this.rows().filter({ hasText: name })).toHaveCount(0, { timeout: 15_000 });
    await clearOrphanOverlays(this.page);
  }

  /**
   * Assert a just-confirmed delete was refused, and return the message.
   * Split from askDelete/confirmDelete so a test can inspect the confirmation text first without
   * re-opening the dialog — a second askDelete would leave the first `.ant-modal-wrap` on screen,
   * intercepting every subsequent click.
   */
  async expectDeleteRefused(name) {
    const err = this.page.locator('.ant-message-error, .ant-message-notice').first();
    await expect(err).toBeVisible({ timeout: 15_000 });
    const text = (await err.innerText()).trim();
    await expect(this.row(name)).toBeVisible();       // still there
    await clearOrphanOverlays(this.page);
    return text;
  }

  /** Attempt a delete that must be refused; returns the error text shown. */
  async deleteExpectingRefusal(name) {
    await this.askDelete(name);
    await this.confirmDelete();
    return this.expectDeleteRefused(name);
  }

  // ── other toolbar actions ─────────────────────────────────────────────────────────────────────
  /** Click Refrescar and wait for the reloaded rows to be rendered (see waitForTableStable). */
  async refresh() {
    await expectClickable(this.button('refresh'));
    await this.armTableWatch();
    await this.button('refresh').click();
    await this.expectLoaded();
  }

  /** Click Exportar and return the triggered download. */
  async export(action = 'export') {
    await expectClickable(this.button(action));
    const [download] = await Promise.all([
      this.page.waitForEvent('download', { timeout: 60_000 }),
      this.button(action).click(),
    ]);
    return download;
  }

  /** Sort by a column header, as a person clicking it. `times` = 1 asc, 2 desc. */
  async sortBy(header, times = 1) {
    const th = this.pane.locator('.ant-table-thead th').filter({ hasText: header }).first();
    for (let i = 0; i < times; i++) {
      await th.click();
      await this.page.waitForTimeout(120);   // AntDesign re-sorts synchronously; let the DOM settle
    }
  }

  // ── tag filter ────────────────────────────────────────────────────────────────────────────────
  /** Filter the list by one or more tags and press Buscar. */
  async filterByTags(...tags) {
    const filter = this.pane.locator('.list-toolbar-filter').first();
    await expect(filter).toBeVisible();
    await filter.locator('.ant-select-selector').first().click();

    const dropdown = this.page.locator('.ant-select-dropdown:visible').last();
    for (const tag of tags) {
      const opt = dropdown.locator('.ant-select-item-option').filter({ hasText: tag }).first();
      await expect(opt).toBeVisible();
      await opt.click();
      // Confirm the pick actually landed as a chip before moving on. Clicking an option in a
      // multiple Select can be swallowed while Blazor is mid-round-trip, and a silently-empty
      // filter then "passes" a search that returned every row.
      await expect(filter.locator('.ant-select-selection-item').filter({ hasText: tag })).toBeVisible();
    }
    await this.page.keyboard.press('Escape');
    await this.armTableWatch();
    await filter.locator('.btn-search').first().click();
    await this.expectLoaded();
  }

  /** Clear the tag filter selection. */
  async clearTagFilter() {
    const filter = this.pane.locator('.list-toolbar-filter').first();
    const clear = filter.locator('.ant-select-clear').first();
    if (await clear.count()) {
      await clear.click({ force: true });
      await this.armTableWatch();
      await filter.locator('.btn-search').first().click();
      await this.expectLoaded();
    }
  }

  /** Which toolbar actions are present at all — the access-gating oracle. */
  async availableActions() {
    const actions = ['add', 'view', 'edit', 'delete', 'refresh', 'export'];
    const present = [];
    for (const a of actions) if (await this.button(a).count()) present.push(a);
    return present;
  }
}

export const list = (page, moduleKey) => new ListPage(page, moduleKey);
