import { createRouter, createWebHistory } from 'vue-router'

import { useAuthStore } from '@/stores/auth'
import ApplicationPage from '@/pages/ApplicationPage.vue'
import CreateFormPage from '@/pages/CreateFormPage.vue'
import ItemsPage from '@/pages/ItemsPage.vue'
import LoginView from '@/views/LoginView.vue'
import ProfilePage from '@/pages/ProfilePage.vue'

const routes = [
  { path: '/', redirect: '/login' },
  { path: '/login', name: 'Login', component: LoginView, meta: { public: true } },
  { path: '/new', name: 'New', component: CreateFormPage },
  { path: '/list', name: 'List', component: ItemsPage },
  { path: '/list/:id', name: 'Application', component: ApplicationPage },
  { path: '/profile', name: 'Profile', component: ProfilePage },
  { path: '/:pathMatch(.*)*', redirect: '/login' },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

router.beforeEach((to) => {
  const auth = useAuthStore()

  if (!auth.isAuthenticated) {
    return to.meta.public ? true : '/login'
  }

  if (to.meta.public) {
    return '/list'
  }

  if (to.path === '/new' && auth.user?.role !== 'DepartmentHead') {
    return '/list'
  }

  return true
})

export default router
