import { createApp } from 'vue';
import App from './App.vue';
import '../../ClientShared/catalog.css';
import './catalog.css';

/** Entry point called by ClientAppHost.razor. */
export function mount(element: HTMLElement) {
  const app = createApp(App);
  const catalog = app.mount(element) as InstanceType<typeof App>;

  return {
    closeModal: () => catalog.closeModal(),
    reloadTags: () => catalog.reloadTags(),
    unmount: () => app.unmount(),
  };
}
