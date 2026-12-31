import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  // Library mode leaves this in the bundle, and the browser has no `process`.
  define: { 'process.env.NODE_ENV': '"production"' },
  build: {
    outDir: '../wwwroot/catalogo-react',
    emptyOutDir: true,
    chunkSizeWarningLimit: 1000,
    lib: {
      entry: 'src/main.tsx',
      formats: ['es'],
      fileName: () => 'catalogo-react.js',
      cssFileName: 'catalogo-react',
    },
  },
});
