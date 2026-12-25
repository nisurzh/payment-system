import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import { mockGet, mockCreate } from './src/api/mockPayments.js'

// Локальный HTTP mock для проверки статусов во вкладке Network.
function mockApi(env) {
  return {
    name: 'payment-mock-api',
    configureServer(server) {
      if (env.VITE_USE_MOCK === 'false') return
      server.middlewares.use(async (req, res, next) => {
        if (req.url?.split('?')[0] !== '/api/payment-requests') return next()
        const options = {
          force500: env.VITE_MOCK_FORCE500 === 'true',
          empty: env.VITE_MOCK_EMPTY === 'true'
        }
        let response
        try {
          if (req.method === 'GET') {
            response = await mockGet(options)
          } else if (req.method === 'POST') {
            let raw = ''
            for await (const chunk of req) raw += chunk
            let body
            try { body = JSON.parse(raw) } catch { body = null }
            response = await mockCreate(body, options)
          } else {
            response = { status: 405, data: { message: 'Метод не поддерживается' } }
          }
        } catch {
          response = { status: 500, data: { message: 'Сервер не смог обработать запрос' } }
        }
        res.statusCode = response.status
        res.setHeader('Content-Type', 'application/json; charset=utf-8')
        res.setHeader('Cache-Control', 'no-store')
        res.end(JSON.stringify(response.data))
      })
    }
  }
}

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), 'VITE_')
  return {
    plugins: [vue(), mockApi(env)],
    server: {
      host: '127.0.0.1',
      port: 5173,
      strictPort: true
    }
  }
})
