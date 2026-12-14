<script setup>
import { useAuthStore } from '@/stores/auth'
import AppHeader from '@/components/AppHeader.vue'

const auth = useAuthStore()
</script>

<template>
  <AppHeader v-if="auth.isAuthenticated" />

  <main>
    <RouterView />
  </main>
</template>

<style scoped>
main {
  width: 100%;
  max-width: 1080px;
  padding: 24px 20px;
  display: flex;
  justify-content: center;
}
</style>
