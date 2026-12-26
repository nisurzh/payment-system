<script setup>
import { useRouter } from 'vue-router'
import { session, signOut, mockMode } from '../services/auth.js'
import { setItems } from '../paymentsStore.js'
const router = useRouter()
function logout() { signOut(); setItems([]); router.push('/login') }
</script>
<template>
  <header>
    <h1>Система согласования заявок на оплату</h1>
    <nav>
      <router-link to="/">Список</router-link>
      <router-link v-if="mockMode || session?.role === 'Manager'" to="/new">Создать</router-link>
      <router-link v-if="!session" to="/login">Вход</router-link>
      <template v-else><span style="align-self:center">{{ session.name }}</span><button @click="logout">Выйти</button></template>
    </nav>
  </header>
</template>
