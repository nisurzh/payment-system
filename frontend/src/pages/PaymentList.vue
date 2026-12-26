<script setup>
import { ref, onMounted } from 'vue'
import PaymentTable from '../components/PaymentTable.vue'
import { items, setItems } from '../paymentsStore.js'
import { getPayments, assignPayment, changeStatus, getDirectors } from '../api/payments.js'
import { useRouter } from 'vue-router'
const router = useRouter()

const screen = ref('loading')
const error = ref('')
const actionError = ref(''), busy = ref(false), directors = ref([])
import { session, mockMode } from '../services/auth.js'
async function update(action, id, value) {
  if (busy.value) return
  busy.value = true; actionError.value = ''
  try { await action(id, value); await load() }
  catch (e) { actionError.value = e.message; if (e.status === 401) await router.push('/login') }
  finally { busy.value = false }
}

async function load() {
  screen.value = 'loading'
  error.value = ''
  try {
    const data = await getPayments()
    if (!Array.isArray(data)) throw new Error('Некорректный ответ сервера')
    if (!mockMode && session.value?.role === 'DepartmentHead') directors.value = await getDirectors()
    setItems(data)
    screen.value = data.length ? 'data' : 'empty'
  } catch (e) {
    setItems([])
    if (e.status === 401) { await router.push('/login'); return }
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
    <PaymentTable v-else-if="screen === 'data'" :items="items" :busy="busy" :directors="directors" @assign="(id, value) => update(assignPayment, id, value)" @status="(id, value) => update(changeStatus, id, value)" />
    <div v-else role="alert">
      <p class="error">{{ error }}</p>
      <button type="button" @click="load">Повторить</button>
    </div>
    <p v-if="actionError" class="error" role="alert">{{ actionError }}</p>
  </section>
</template>

<style scoped>
.error { color: #c62828; }
</style>
