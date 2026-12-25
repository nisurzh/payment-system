import { createRouter, createWebHistory } from 'vue-router'

import PaymentList from './pages/PaymentList.vue'
import PaymentNew from './pages/PaymentNew.vue'
import Login from './pages/Login.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: PaymentList },
    { path: '/new', component: PaymentNew },
    { path: '/login', component: Login }
  ]
})