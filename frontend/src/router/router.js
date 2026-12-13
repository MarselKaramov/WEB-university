import { createRouter, createWebHistory } from 'vue-router'

import ApplicationPage from '@/pages/ApplicationPage.vue'
import CreateFormPage from '@/pages/CreateFormPage.vue'
import ItemsPage from '@/pages/ItemsPage.vue'
import LoginPage from '@/pages/LoginPage.vue'

const routes = [
  { path: '/', redirect: '/login' },
  { path: '/login', name: 'Login', component: LoginPage },
  { path: '/new', name: 'New', component: CreateFormPage },
  { path: '/list', name: 'List', component: ItemsPage },
  { path: '/list/:id', name: 'Application', component: ApplicationPage },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router