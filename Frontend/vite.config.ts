import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import { fileURLToPath, URL } from 'node:url'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url))
    }
  },
  server: {
    port: 3000,
    proxy: {
      // Proxying API requests to the local .NET backend
      '/api': {
        target: 'http://localhost:5206',
        changeOrigin: true,
        secure: false // Since it's a local self-signed cert
      },
      '/register': {
        target: 'http://localhost:5206',
        changeOrigin: true,
        secure: false
      },
      '/login': {
        target: 'http://localhost:5206',
        changeOrigin: true,
        secure: false
      },
      '/uploads': {
        target: 'http://localhost:5206',
        changeOrigin: true,
        secure: false
      }
    }
  }
})
