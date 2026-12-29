import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    // La web y la API comparten dirección, igual que con nginx en Docker: sin CORS y con la cookie de sesión.
    proxy: { '/api': process.env.API_URL ?? 'http://localhost:5219' },
  },
});
