import { test } from 'node:test'
import assert from 'node:assert/strict'
import { mockGet, mockCreate } from '../src/api/mockPayments.js'

const body = { title: 'Оплата материалов', description: 'Оплата материалов по договору', amount: 18000, counterpartyId: 2 }

test('Mock: list, create 201, validation 400, simulated 500, empty list', async () => {
  const start = await mockGet()
  assert.equal(start.status, 200)
  assert.equal(start.data.length, 2)
  const created = await mockCreate(body)
  assert.equal(created.status, 201)
  assert.equal(created.data.status, 'New')
  assert.equal(created.data.id, 3)
  assert.equal(created.data.number, 1003)
  const invalid = await mockCreate({ ...body, title: 'abc' })
  assert.equal(invalid.status, 400)
  assert.ok(invalid.data.errors.title)
  assert.equal((await mockCreate(body, { force500: true })).status, 500)
  assert.equal((await mockGet({ force500: true })).status, 500)
  assert.deepEqual((await mockGet({ empty: true })).data, [])
  const final = await mockGet()
  assert.equal(final.data.length, 3)
  assert.deepEqual(final.data.find(x => x.id === created.data.id), created.data)
  console.log('GET 200; POST 201 id=3 number=1003 New; POST 400; POST/GET 500; GET empty []; rejected writes did not change count.')
})
