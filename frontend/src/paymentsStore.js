import { ref } from 'vue'

// Единственный клиентский массив; записи приходят из API.
export const items = ref([])

export function setItems(data) {
  items.value = data
}

export function addItem(item) {
  // id и number уже сформированы API.
  if (!items.value.some(existing => existing.id === item.id)) items.value.push(item)
}
