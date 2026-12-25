<script setup>
import { ref, onMounted } from 'vue'
import PaymentTable from '../components/PaymentTable.vue'
import { items, setItems } from '../paymentsStore.js'
import { getPayments } from '../api/payments.js'

const screen = ref('loading')
const error = ref('')

async function load() {
  screen.value = 'loading'
  error.value = ''
  try {
    const data = await getPayments()
    if (!Array.isArray(data)) throw new Error('Некорректный ответ сервера')
    setItems(data)
    screen.value = data.length ? 'data' : 'empty'
  } catch (e) {
    error.value = e.message || 'Не удалось загрузить заявки'
    screen.value = 'error'
  }
}

onMounted(load)
</script>

<template>
  <section>
    <h2>Список заявок на оплату</h2>
    <p v-if="screen === 'loading'" role="status">Загрузка…</p>
    <p v-else-if="screen === 'empty'">Записей пока нет</p>
    <PaymentTable v-else-if="screen === 'data'" :items="items" />
    <div v-else role="alert">
      <p class="error">{{ error }}</p>
      <button type="button" @click="load">Повторить</button>
    </div>
  </section>
</template>

<style scoped>
.error { color: #c62828; }
</style>
