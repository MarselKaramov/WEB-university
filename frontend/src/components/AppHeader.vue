<script setup>
import { computed } from 'vue'
import { RouterLink, useRouter } from 'vue-router'

import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const auth = useAuthStore()

const canCreate = computed(() => auth.user?.role === 'DepartmentHead')

function onLogout() {
  auth.logout()
  router.push('/login')
}
</script>

<template>
  <header>
    <nav>
      <RouterLink v-if="canCreate" to="/new">Создание заявки</RouterLink>
      <RouterLink to="/list">Список</RouterLink>
      <RouterLink to="/profile">Профиль</RouterLink>
      <span class="who">{{ auth.user.fullName }}</span>
      <button type="button" @click="onLogout">Выйти</button>
    </nav>
  </header>
</template>

<style scoped>
header {
  width: 100%;
  background: var(--surface);
  border-bottom: 1px solid var(--border);
  box-shadow: var(--shadow);
}

nav {
  max-width: 1080px;
  margin: 0 auto;
  padding: 14px 20px;
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 8px;
  flex-wrap: wrap;
}

nav a,
nav button {
  padding: 8px 14px;
  color: var(--text-muted);
  text-decoration: none;
  font-weight: 500;
  border-radius: var(--radius);
  background: transparent;
  border: none;
  cursor: pointer;
  font: inherit;
}

nav a:hover,
nav button:hover {
  color: var(--primary);
  background: var(--bg-accent);
}

nav a.router-link-active {
  color: var(--primary);
  background: var(--bg-accent);
  font-weight: 600;
}

.who {
  color: var(--text);
  font-weight: 600;
}
</style>
