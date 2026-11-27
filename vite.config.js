import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

const apiTarget = process.env.VITE_API_PROXY_TARGET || 'http://localhost:5080'

/**
 * Legacy catalogue URLs become real HTTP 301s whenever the backend is reachable.
 * The SPA keeps matching client redirects as a fallback for static hosts.
 */
function permanentCatalogRedirects() {
  const middleware = async (req, res, next) => {
    try {
      const pathname = decodeURIComponent(new URL(req.url || '/', 'http://localhost').pathname)
      const direct = pathname.match(/^\/product\/([^/]+)\/?$/)
      const slugId = pathname.match(/^\/products\/([^/]+--[^/]+)\/?$/)
      const raw = direct?.[1] || slugId?.[1]
      if (!raw) return next()

      const identifier = slugId ? raw.split('--').pop() : raw
      const url = identifier.includes('-') && identifier.length !== 36
        ? `${apiTarget}/api/Product/by-slug/${encodeURIComponent(identifier)}`
        : `${apiTarget}/api/Product/${encodeURIComponent(identifier)}`

      const response = await fetch(url, { headers: { Accept: 'application/json' } })
      if (!response.ok) return next()
      const payload = await response.json()
      const product = payload?.data ?? payload
      if (!product?.slug || !product?.categorySlug) return next()

      res.statusCode = 301
      res.setHeader('Location', `/products/${product.categorySlug}/${product.slug}`)
      res.end()
    } catch {
      return next()
    }
  }

  return {
    name: 'carthage-permanent-catalog-redirects',
    configureServer(server) {
      server.middlewares.use(middleware)
    },
    configurePreviewServer(server) {
      server.middlewares.use(middleware)
    },
  }
}

export default defineConfig({
  plugins: [react(), permanentCatalogRedirects()],
  server: {
    host: '0.0.0.0',
    port: 5173,
    // Allow the Arena preview host and any proxied origin.
    allowedHosts: true,
    cors: true,
    proxy: {
      '/api': {
        target: apiTarget,
        changeOrigin: true,
        secure: false,
      },
      '/uploads': {
        target: apiTarget,
        changeOrigin: true,
        secure: false,
      },
    },
  },
  preview: {
    host: '0.0.0.0',
    port: 4173,
    allowedHosts: true,
  },
  build: {
    target: 'es2019',
    cssCodeSplit: true,
    rollupOptions: {
      output: {
        manualChunks: {
          three: ['three', '@react-three/fiber', '@react-three/drei'],
          motion: ['framer-motion'],
          gsap: ['gsap'],
        },
      },
    },
  },
})
