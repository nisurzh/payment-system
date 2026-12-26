<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { addItem } from '../paymentsStore.js'
import { createPayment, getCounterparties } from '../api/payments.js'

import { mockMode } from '../services/auth.js'
const counterparties = ref([]), directoryReady = ref(mockMode)
const router = useRouter()
const titleInput = ref(null)
const submitting = ref(false)

const form = ref({
  title: '',
  counterpartyId: '',
  amount: '',
  description: ''
})

const errors = ref({})
const apiError = ref('')
// Только для проверки серверного отказа 400; в обычном режиме false.
const testServerValidation = import.meta.env.VITE_TEST_SERVER_VALIDATION === 'true' 

onMounted(async () => {
  titleInput.value?.focus()
  if (!mockMode) {
    try { counterparties.value = await getCounterparties(); directoryReady.value = true }
    catch (e) { apiError.value = e.message; if (e.status === 401) await router.push('/login') }
  }
})

function validate() {
  errors.value = {}

  const title = form.value.title.trim()
  const description = form.value.description.trim()
  const counterpartyId = form.value.counterpartyId
  const amount = form.value.amount

  if (!testServerValidation && (title.length < 5 || title.length > 80)) {
    errors.value.title = 'Тема: от 5 до 80 символов'
  }

  if (!Number.isInteger(counterpartyId) || counterpartyId <= 0) {
    errors.value.counterpartyId =
      'Введите целое число больше нуля'
  }

  if (!Number.isFinite(amount) || amount <= 0) {
    errors.value.amount =
      'Сумма должна быть больше нуля'
  }

  if (description.length < 10 || description.length > 500) {
    errors.value.description =
      'Описание: от 10 до 500 символов'
  }

  return Object.keys(errors.value).length === 0
}

async function onCreate() {
  if (submitting.value) return

  apiError.value = ''
  if (!validate()) return

  submitting.value = true

  try {
    const created = await createPayment({
      title: form.value.title.trim(),
      counterpartyId: form.value.counterpartyId,
      amount: form.value.amount,
      description: form.value.description.trim()
    })

    addItem(created)
    errors.value = {}

    form.value = {
      title: '',
      counterpartyId: '',
      amount: '',
      description: ''
    }

    await router.push('/')
  } catch (e) {
    apiError.value = e.message || 'Не удалось создать заявку'
    if (e.status === 400) errors.value = e.errors || {}
    if (e.status === 401) await router.push('/login')
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <section>
    <h2>Создание заявки на оплату</h2>

    <form @submit.prevent="onCreate" novalidate>

      <label for="title">Тема (5–80 символов)</label>
      <input
        id="title"
        name="title"
        ref="titleInput"
        v-model="form.title"
        :class="{ invalid: errors.title }"
      />
      <span v-if="errors.title" class="error">
        {{ errors.title }}
      </span>

      <label for="counterpartyId">ID контрагента</label>
      <select v-if="!mockMode" id="counterpartyId" v-model.number="form.counterpartyId" :disabled="!directoryReady">
        <option value="" disabled>Выберите контрагента</option>
        <option v-for="c in counterparties" :key="c.id" :value="c.id">{{ c.name }} ({{ c.id }})</option>
      </select>
      <input v-else
        id="counterpartyId"
        name="counterpartyId"
        type="number"
        v-model.number="form.counterpartyId"
        :class="{ invalid: errors.counterpartyId }"
      />
      <span v-if="errors.counterpartyId" class="error">
        {{ errors.counterpartyId }}
      </span>

      <label for="amount">Сумма оплаты, руб.</label>
      <input
        id="amount"
        name="amount"
        type="number"
        step="0.01"
        v-model.number="form.amount"
        :class="{ invalid: errors.amount }"
      />
      <span v-if="errors.amount" class="error">
        {{ errors.amount }}
      </span>

      <label for="description">
        Описание (10–500 символов)
      </label>
      <textarea
        id="description"
        name="description"
        rows="5"
        v-model="form.description"
        :class="{ invalid: errors.description }"
      ></textarea>
      <span v-if="errors.description" class="error">
        {{ errors.description }}
      </span>

      <p v-if="apiError" class="error" role="alert">{{ apiError }}</p>
      <button type="submit" :disabled="submitting || !directoryReady">
        {{ submitting ? 'Создаём…' : 'Создать заявку' }}
      </button>

    </form>
  </section>
</template>

<style scoped>
.error {
  color: #c62828;
  font-size: 13px;
}

.invalid {
  border-color: #c62828;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>
