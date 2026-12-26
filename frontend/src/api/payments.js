import { session, signOut, mockMode } from '../services/auth.js'
const baseUrl = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000').replace(/\/+$/, '')
const resource = '/api/payment-requests'
export class ApiError extends Error {
  constructor(message, status = null, errors = {}) { super(message); this.status = status; this.errors = errors }
}
async function request(method, body, path = resource) {
  const url = mockMode ? path : baseUrl + path
  const options = { method, headers: {} }
  if (!mockMode && session.value?.token) options.headers.Authorization = 'Bearer ' + session.value.token
  if (body !== undefined) { options.headers['Content-Type'] = 'application/json'; options.body = JSON.stringify(body) }
  let response
  try { response = await fetch(url, options) } catch { throw new ApiError('Нет связи с сервером') }
  const data = await response.json().catch(() => null)
  if (!response.ok) {
    if (response.status === 401) { signOut(); throw new ApiError(data?.title || 'Войдите в систему', 401) }
    if (response.status === 403) throw new ApiError('Недостаточно прав', 403)
    if (response.status === 400) {
      const errors = Object.fromEntries(Object.entries(data?.errors || {}).map(([k,v]) => [k[0].toLowerCase()+k.slice(1), Array.isArray(v)?v.join(' '):v]))
      throw new ApiError('Проверьте поля', 400, errors)
    }
    if (response.status >= 500) throw new ApiError('Сервер не смог обработать запрос', response.status)
    throw new ApiError(data?.title || `Ошибка запроса (HTTP ${response.status})`, response.status)
  }
  if (data === null) throw new ApiError('Некорректный ответ сервера', response.status)
  return data
}
export const getPayments = () => request('GET')
export const createPayment = body => request('POST', body)
export const login = body => request('POST', body, '/api/auth/login')
export const assignPayment = (id, assigneeUserId) => request('PATCH', {assigneeUserId}, `${resource}/${id}/assignee`)
export const changeStatus = (id, status) => request('PATCH', {status}, `${resource}/${id}/status`)

export const getDirectors = () => request('GET', undefined, '/api/directors')
export const getCounterparties = () => request('GET', undefined, '/api/counterparties')
