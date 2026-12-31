import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';

export default defineConfig({
  // The images are served by the app from wwwroot/img; without this the compiler tries to bundle them.
  plugins: [vue({ template: { transformAssetUrls: false } })],
  // Library mode leaves these in the bundle, and the browser has no `process`.
  define: {
    'process.env.NODE_ENV': '"production"',
    __VUE_OPTIONS_API__: 'true',
    __VUE_PROD_DEVTOOLS__: 'false',
    __VUE_PROD_HYDRATION_MISMATCH_DETAILS__: 'false',
  },
  build: {
    outDir: '../wwwroot/catalogo-vue',
    emptyOutDir: true,
    chunkSizeWarningLimit: 1500,
    lib: {
      entry: 'src/main.ts',
      formats: ['es'],
      fileName: () => 'catalogo-vue.js',
      cssFileName: 'catalogo-vue',
    },
  },
});
