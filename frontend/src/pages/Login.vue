<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/payments.js'
import { signIn, mockMode } from '../services/auth.js'
const router = useRouter(), username = ref(''), password = ref(''), error = ref(''), busy = ref(false)
async function submit() {
  if (mockMode || busy.value) return
  busy.value = true; error.value = ''
  try { signIn(await login({login: username.value.trim(), password: password.value})); password.value = ''; await router.push('/') }
  catch (e) { error.value = e.message }
  finally { busy.value = false }
}
</script>
<template>
  <section>
    <h2>Вход в систему</h2>
    <form @submit.prevent="submit">
      <label for="login">Логин</label><input id="login" v-model="username" autocomplete="username" required />
      <label for="password">Пароль</label><input id="password" v-model="password" type="password" autocomplete="current-password" required />
      <p v-if="error" role="alert" style="color:#c62828">{{ error }}</p>
      <button type="submit" :disabled="busy">{{ busy ? 'Вход…' : 'Войти' }}</button>
    </form>
  </section>
</template>
