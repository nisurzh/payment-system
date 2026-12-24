<script setup>
import { ref, nextTick } from 'vue'

const screen = ref('list')
const titleInput = ref(null)

const items = [
  { id: 1, number: 1001, title: 'Оплата аренды оборудования', counterpartyId: 3, amount: 25000, status: 'New' },
  { id: 2, number: 1002, title: 'Оплата канцелярских товаров', counterpartyId: 4, amount: 8500, status: 'InProgress' }
]

async function showScreen(value) {
  screen.value = value
  if (value === 'new') {
    await nextTick()
    titleInput.value?.focus()
  }
}
</script>

<template>
  <header class="header">
    <h1>Система согласования заявок на оплату</h1>
    <nav aria-label="Экраны приложения">
      <button type="button" :aria-pressed="screen === 'list'" @click="showScreen('list')">Список</button>
      <button type="button" :aria-pressed="screen === 'new'" @click="showScreen('new')">Создать</button>
      <button type="button" :aria-pressed="screen === 'login'" @click="showScreen('login')">Вход</button>
    </nav>
  </header>

  <main>
    <section v-if="screen === 'list'">
      <h2>Список заявок на оплату</h2>
      <p>Тестовые данные</p>
      <div class="table-wrap">
        <table>
          <thead>
            <tr>
              <th scope="col">Номер</th>
              <th scope="col">Тема</th>
              <th scope="col">ID контрагента</th>
              <th scope="col">Сумма, руб.</th>
              <th scope="col">Статус</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in items" :key="item.id">
              <td>{{ item.number }}</td>
              <td>{{ item.title }}</td>
              <td>{{ item.counterpartyId }}</td>
              <td>{{ item.amount.toFixed(2) }}</td>
              <td>{{ item.status }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </section>

    <section v-else-if="screen === 'new'">
      <h2>Создание заявки</h2>
      <form @submit.prevent>
        <label for="title">Тема (5–80 символов)</label>
        <input id="title" ref="titleInput" name="title" type="text" autofocus />

        <label for="counterpartyId">ID контрагента</label>
        <input id="counterpartyId" name="counterpartyId" type="number" />

        <label for="description">Описание (10–500 символов)</label>
        <textarea id="description" name="description" rows="4"></textarea>

        <label for="amount">Сумма оплаты, руб.</label>
        <input id="amount" name="amount" type="number" step="0.01" />

        <button type="submit" class="primary">Создать</button>
      </form>
    </section>

    <section v-else-if="screen === 'login'">
      <h2>Вход в систему</h2>
      <form @submit.prevent>
        <label for="login">Логин</label>
        <input id="login" name="login" type="text" autocomplete="username" />

        <label for="password">Пароль</label>
        <input id="password" name="password" type="password" autocomplete="current-password" />

        <button type="submit" class="primary">Войти</button>
      </form>
    </section>
  </main>
</template>

<style scoped>
:global(body) {
  margin: 0;
  font-family: Arial, sans-serif;
  background: #f3f5f8;
  color: #243247;
}
:global(*) { box-sizing: border-box; }
.header { background: #243b55; color: white; padding: 24px max(20px, calc((100% - 1000px) / 2)); }
h1 { font-size: 24px; margin: 0 0 18px; }
nav { display: flex; flex-wrap: wrap; gap: 8px; }
button { font: inherit; border: 1px solid #aebbd0; background: white; color: #243b55; border-radius: 5px; padding: 9px 16px; cursor: pointer; }
nav button[aria-pressed="true"], .primary { background: #235d9e; border-color: #235d9e; color: white; }
button:focus-visible, input:focus-visible, textarea:focus-visible { outline: 3px solid #537dbe; outline-offset: 3px; }
main { max-width: 1000px; margin: 28px auto; padding: 0 16px; }
section { background: white; border: 1px solid #d6dde6; border-radius: 8px; padding: 24px; }
h2 { margin: 0 0 18px; font-size: 21px; }
.table-wrap { overflow-x: auto; }
table { width: 100%; border-collapse: collapse; }
th, td { padding: 12px; text-align: left; border: 1px solid #d6dde6; }
th { background: #edf2f8; }
form { max-width: 520px; display: flex; flex-direction: column; gap: 8px; }
label { font-weight: bold; margin-top: 6px; }
input, textarea { font: inherit; padding: 10px; border: 1px solid #9aa8bb; border-radius: 4px; width: 100%; }
textarea { resize: vertical; }
form button { align-self: flex-start; margin-top: 10px; }
.note { color: #48566a; font-size: 14px; }
</style>
