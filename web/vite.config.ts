/// <reference types="vitest/config" />
// About this file: Vite runs the page on http://localhost:5173 and passes /api calls to the .NET API
// on port 5080. It also sets up the Vitest tests (jsdom simulates a browser).
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: { port: 5173, open: true, proxy: { '/api': 'http://localhost:5080' } },
  test: { environment: 'jsdom', setupFiles: ['./src/setupTests.ts'] },
});
