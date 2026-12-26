<script setup>
import { reactive } from 'vue'
import { session, mockMode } from '../services/auth.js'
defineProps({ items: { type: Array, required: true }, busy: Boolean, directors: { type: Array, default: () => [] } })
const emit = defineEmits(['assign', 'status'])
const selected = reactive({})
const canAssign = item => !mockMode && session.value?.role === 'DepartmentHead' && item.status === 'New'
const own = item => !mockMode && session.value?.role === 'Director' && item.assigneeUserId === session.value.id
</script>
<template>
  <div class="table-wrap">
    <table>
      <thead><tr><th scope="col">ID</th><th scope="col">Номер</th><th scope="col">Тема</th><th scope="col">ID контрагента</th><th scope="col">Сумма, руб.</th><th scope="col">Статус</th><th scope="col">Описание</th><th v-if="!mockMode" scope="col">Исполнитель / действия</th></tr></thead>
      <tbody><tr v-for="item in items" :key="item.id">
        <td>{{ item.id }}</td><td>{{ item.number }}</td><td>{{ item.title }}</td><td>{{ item.counterpartyId }}</td><td>{{ Number(item.amount).toFixed(2) }}</td><td>{{ item.status }}</td><td style="overflow-wrap:anywhere;white-space:pre-wrap">{{ item.description }}</td>
        <td v-if="!mockMode" class="actions">
          <span>{{ item.assigneeUserId == null ? 'Не назначен' : 'ID: ' + item.assigneeUserId }}</span>
          <template v-if="canAssign(item)">
            <select v-model.number="selected[item.id]" :aria-label="'Директор для заявки ' + item.number" :disabled="busy"><option :value="undefined" disabled>Выберите директора</option><option v-for="director in directors" :key="director.id" :value="director.id">{{ director.name }} ({{ director.id }})</option></select>
            <button :disabled="busy || !selected[item.id]" @click="emit('assign', item.id, selected[item.id])">Назначить</button>
            <button :disabled="busy" @click="emit('status', item.id, 'Cancelled')">Отклонить</button>
          </template>
          <button v-if="own(item) && item.status === 'New'" :disabled="busy" @click="emit('status', item.id, 'InProgress')">В работу</button>
          <template v-if="own(item) && item.status === 'InProgress'">
            <button :disabled="busy" @click="emit('status', item.id, 'Closed')">Подтвердить оплату</button>
            <button :disabled="busy" @click="emit('status', item.id, 'Cancelled')">Отклонить</button>
          </template>
        </td>
      </tr></tbody>
    </table>
  </div>
</template>
<style scoped>
.actions { min-width: 180px; }
.actions button, .actions select { display:block; margin-top:6px; width:100%; font:inherit; }
.actions select { padding:6px; }
button:disabled { opacity:.5; cursor:not-allowed; }
</style>
