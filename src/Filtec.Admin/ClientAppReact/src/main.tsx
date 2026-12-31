import { createRef } from 'react';
import { createRoot } from 'react-dom/client';
import { App, type CatalogHandle } from './App';
import '../../ClientShared/catalog.css';
import './catalog.css';

/** Entry point called by CatalogoReact.razor. */
export function mount(element: HTMLElement) {
  const handle = createRef<CatalogHandle>();
  const root = createRoot(element);
  root.render(<App ref={handle} />);

  return {
    closeModal: () => handle.current?.closeModal(),
    reloadTags: () => handle.current?.reloadTags(),
    unmount: () => root.unmount(),
  };
}
