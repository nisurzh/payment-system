// Mock API: данные находятся в памяти процесса Vite.
const delay = ms => new Promise(resolve => setTimeout(resolve, ms))
const records = [
  { id: 1, number: 1001, title: 'Оплата аренды оборудования', counterpartyId: 3, amount: 25000, description: 'Оплата аренды оборудования за месяц', status: 'New', createdByUserId: 2, assigneeUserId: null, createdAt: '2026-10-18T10:30:00Z' },
  { id: 2, number: 1002, title: 'Оплата канцелярских товаров', counterpartyId: 4, amount: 8500, description: 'Закупка товаров для сотрудников', status: 'InProgress', createdByUserId: 2, assigneeUserId: null, createdAt: '2026-10-18T11:00:00Z' }
]
let nextId = 3
let nextNumber = 1003
const result = (status, data) => ({ ok: status >= 200 && status < 300, status, data })

export async function mockGet({ force500 = false, empty = false } = {}) {
  await delay(500)
  if (force500) return result(500, { message: 'Сервер не смог обработать запрос' })
  return result(200, empty ? [] : records.map(item => ({ ...item })))
}

export async function mockCreate(body, { force500 = false } = {}) {
  await delay(500)
  if (force500) return result(500, { message: 'Сервер не смог обработать запрос' })
  const title = typeof body?.title === 'string' ? body.title.trim() : ''
  const description = typeof body?.description === 'string' ? body.description.trim() : ''
  const errors = {}
  if (title.length < 5 || title.length > 80) errors.title = 'Тема: от 5 до 80 символов'
  if (!Number.isInteger(body?.counterpartyId) || body.counterpartyId <= 0) errors.counterpartyId = 'Введите целое число больше нуля'
  if (!Number.isFinite(body?.amount) || body.amount <= 0) errors.amount = 'Сумма должна быть больше нуля'
  if (description.length < 10 || description.length > 500) errors.description = 'Описание: от 10 до 500 символов'
  if (Object.keys(errors).length) return result(400, { message: 'Проверьте поля', errors })
  const item = {
    id: nextId++, number: nextNumber++, title, description,
    counterpartyId: body.counterpartyId, amount: body.amount,
    status: 'New', createdByUserId: 2, assigneeUserId: null,
    createdAt: new Date().toISOString()
  }
  records.push(item)
  return result(201, { ...item })
}
