import { ref } from 'vue'
export const mockMode = import.meta.env.VITE_USE_MOCK === 'true'
export const session = ref(null)
export function signIn(data) { session.value = data }
export function signOut() { session.value = null }
