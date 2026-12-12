import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    // request ke /api/... diteruskan ke backend .NET
    proxy: { '/api': { target: 'http://localhost:5220', changeOrigin: true, rewrite: (p) => p.replace(/^\/api/, '') } },
  },
})
