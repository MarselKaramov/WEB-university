import { defineStore } from 'pinia'
import { computed, ref } from 'vue'

import { login as loginRequest, logout as clearToken } from '@/services/auth'
import { getToken } from '@/services/http'

const userKey = 'user'

function readUser() {
  const raw = sessionStorage.getItem(userKey)
  if (!raw || !getToken()) {
    return null
  }

  try {
    return JSON.parse(raw)
  } catch {
    return null
  }
}

export const useAuthStore = defineStore('auth', () => {
  const user = ref(readUser())
  const isAuthenticated = computed(() => user.value != null)

  async function login(loginName, password) {
    const data = await loginRequest(loginName, password)
    user.value = {
      userId: data.userId ?? data.UserId,
      login: data.login ?? data.Login,
      fullName: data.fullName ?? data.FullName,
      role: data.role ?? data.Role,
    }
    sessionStorage.setItem(userKey, JSON.stringify(user.value))
    return data
  }

  function logout() {
    clearToken()
    user.value = null
    sessionStorage.removeItem(userKey)
  }

  return { user, isAuthenticated, login, logout }
})
