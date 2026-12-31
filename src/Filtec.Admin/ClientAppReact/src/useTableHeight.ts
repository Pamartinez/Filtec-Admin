import { useEffect, useRef, useState } from 'react';
import { watchTableHeight } from '../../ClientShared/tableHeight';

export function useTableHeight() {
  const container = useRef<HTMLDivElement>(null);
  const [height, setHeight] = useState(200);

  useEffect(() => watchTableHeight(container.current!, 'rc', setHeight), []);

  return { container, height };
}
