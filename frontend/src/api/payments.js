const baseUrl = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000').replace(/\/+$/, '')
const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const resource = '/api/payment-requests'

export class ApiError extends Error {
  constructor(message, status = null, errors = {}) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.errors = errors
  }
}

async function request(method, body) {
  // В режиме mock запрос идёт в локальный обработчик Vite.
  // При отключении mock тот же контракт используется для ASP.NET Core.
  const url = USE_MOCK ? resource : baseUrl + resource
  const options = { method }
  if (body !== undefined) {
    options.headers = { 'Content-Type': 'application/json' }
    options.body = JSON.stringify(body)
  }
  let response
  try {
    response = await fetch(url, options)
  } catch {
    throw new ApiError('Нет связи с сервером')
  }
  const data = await response.json().catch(() => null)
  if (!response.ok) {
    if (response.status === 400) throw new ApiError('Проверьте поля', 400, data?.errors || {})
    if (response.status >= 500) throw new ApiError('Сервер не смог обработать запрос', response.status)
    throw new ApiError(`Ошибка запроса (HTTP ${response.status})`, response.status)
  }
  if (data === null) throw new ApiError('Некорректный ответ сервера', response.status)
  return data
}

export function getPayments() {
  return request('GET')
}

export function createPayment(body) {
  return request('POST', body)
}
