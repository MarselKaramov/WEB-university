import { createRouter, createWebHistory } from 'vue-router'

import CreateFormPage from '@/pages/CreateFormPage.vue'
import ItemsPage from '@/pages/ItemsPage.vue'
import LoginPage from '@/pages/LoginPage.vue'

const routes = [
  { path: '/', redirect: '/login' },
  { path: '/login', name: 'Login', component: LoginPage },
  { path: '/new', name: 'New', component: CreateFormPage },
  { path: '/list', name: 'List', component: ItemsPage },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router