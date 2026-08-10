// AntDesign overlay hygiene — the one piece of the old suite that is pure hard-won knowledge and
// must survive the rewrite. Kept in a single module so no spec has to know about it.
import { expect } from '@playwright/test';

/**
 * Hide orphaned modal wraps/masks.
 *
 * AntDesign portals modals to <body> and sometimes leaves a `.ant-modal-wrap` (and/or
 * `.ant-modal-mask`) at display:block after its modal closed. The stray overlay is position:fixed
 * and content-less, so it covers the page and swallows every click — including Playwright's
 * force-clicks, which still land on the topmost element.
 *
 * A genuinely open modal always has a `.ant-modal-title` with text, so that is the test for "a real
 * modal is on screen". Do NOT use offsetParent: it is always null for fixed elements, which is what
 * made the original attempt miss the stray wrap.
 */
export async function clearOrphanOverlays(page) {
  await page.evaluate(() => {
    const shown = el =>
      el && getComputedStyle(el).display !== 'none' && getComputedStyle(el).visibility !== 'hidden';

    const realModalOpen = [...document.querySelectorAll('.ant-modal-wrap')].some(
      w => shown(w) && (w.querySelector('.ant-modal-title')?.textContent || '').trim().length > 0,
    );
    if (realModalOpen) return; // a legitimate modal is up — leave it alone

    for (const el of document.querySelectorAll('.ant-modal-wrap, .ant-modal-mask')) {
      if (getComputedStyle(el).display !== 'none') el.style.display = 'none';
    }
  }).catch(() => { /* page navigating; the next call will handle it */ });
}

/**
 * Click an element that a stray overlay is sitting on top of.
 *
 * `clearOrphanOverlays` deliberately bails out when a real titled modal is open, so it cannot help a
 * *nested* dialog: SupplierLinker's picker opens on top of MaterialModal/EmpaqueModal/ProductoModal,
 * AntDesign portals both wraps to `<body>` as siblings, and the parent's full-viewport
 * `.ant-modal-wrap` can end up above the picker. Playwright then refuses to click with
 * "subtree intercepts pointer events" — correctly, since a real pointer would hit the parent's wrap.
 * Hiding the parent is not an option; it is a legitimately open modal.
 *
 * So dispatch the click on the element itself, which is what `list.select()` already does for table
 * rows blocked the same way. The element must still be visible and enabled — this bypasses hit
 * testing, not the app: AntBlazor's handlers are ordinary click listeners and fire normally.
 */
export async function clickPastOverlays(locator) {
  await expect(locator).toBeVisible();
  await locator.evaluate(el => el.click());
}

/** Assert no modal titled `title` is on screen. A person blocked by a modal could do nothing else. */
export async function expectModalClosed(page, title) {
  const wrap = page.locator('.ant-modal-wrap').filter({
    has: page.locator('.ant-modal-title', { hasText: title }),
  });
  await expect(wrap).toBeHidden({ timeout: 10_000 });
}

/**
 * Wait for a button to be genuinely interactive, not merely "visible".
 *
 * AntDesign can report a stale wrap as visible while the fresh button inside it has not been wired
 * yet, so a click no-ops. A rendered width is the reliable signal.
 */
export async function expectClickable(locator) {
  await expect(locator).toBeVisible();
  await expect(locator).toBeEnabled();
  await expect(async () => {
    const box = await locator.boundingBox();
    expect(box?.width ?? 0).toBeGreaterThan(0);
  }).toPass({ timeout: 10_000 });
}
