import { useEffect, useRef, useState } from 'react';

/** Same calculation as wwwroot/js/tableHeight.js: the table body fills the rest of the window. */
export function useTableHeight() {
  const container = useRef<HTMLDivElement>(null);
  const [height, setHeight] = useState(200);

  useEffect(() => {
    const element = container.current!;
    const measure = () => {
      // A hidden module pane has no size; keep the last value until it is shown again.
      if (element.offsetParent === null) return;
      const heightOf = (selector: string) => element.querySelector(selector)?.getBoundingClientRect().height ?? 0;
      const available = window.innerHeight - element.getBoundingClientRect().top - 32;
      setHeight(Math.max(200, available - heightOf('.list-toolbar') - heightOf('.rc-table-thead')));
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
  }, []);

  return { container, height };
}
