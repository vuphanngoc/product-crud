import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    host: true,         // cho phép truy cập từ ngoài (Codespaces)
    port: 5173,
    allowedHosts: true, // chấp nhận domain *.app.github.dev của Codespaces
    proxy: {
      // Mọi request /api/... được chuyển sang backend C#
      '/api': 'http://localhost:5000',
    },
  },
})
