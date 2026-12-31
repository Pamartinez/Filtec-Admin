/**
 * Same calculation as wwwroot/js/tableHeight.js: the table body fills the rest of the window.
 * `prefix` is the Ant Design class prefix of the app. Returns a function that stops watching.
 */
export function watchTableHeight(element: HTMLElement, prefix: string, onHeight: (height: number) => void) {
  const measure = () => {
    // A hidden module pane has no size; keep the last value until it is shown again.
    if (element.offsetParent === null) return;
    const heightOf = (selector: string) => element.querySelector(selector)?.getBoundingClientRect().height ?? 0;
    // Same short-screen rule as wwwroot/js/tableHeight.js.
    const available = window.matchMedia('(max-height: 500px)').matches
      ? window.innerHeight - 8 + heightOf('.list-toolbar')
      : window.innerHeight - element.getBoundingClientRect().top - 32;
    onHeight(Math.max(200, available - heightOf('.list-toolbar') - heightOf(`.${prefix}-table-thead`)));
  };

  const observer = new ResizeObserver(measure);
  observer.observe(element);
  const toolbar = element.querySelector('.list-toolbar');
  if (toolbar) observer.observe(toolbar);
  window.addEventListener('resize', measure);
  measure();

  return () => {
    observer.disconnect();
    window.removeEventListener('resize', measure);
  };
}
