import { createRouter, createWebHistory } from 'vue-router'
import PaymentList from './pages/PaymentList.vue'
import PaymentNew from './pages/PaymentNew.vue'
import Login from './pages/Login.vue'
import { session, mockMode } from './services/auth.js'
export const router = createRouter({ history: createWebHistory(), routes: [
  { path: '/', component: PaymentList }, { path: '/new', component: PaymentNew }, { path: '/login', component: Login }
] })
router.beforeEach(to => {
  if (mockMode) return true
  if (to.path !== '/login' && !session.value) return '/login'
  if (to.path === '/new' && session.value?.role !== 'Manager') return '/'
  return true
})
