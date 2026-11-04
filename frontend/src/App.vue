<script setup>
import AppHeader from '@/components/AppHeader.vue'
</script>

<template>
  <AppHeader />

  <main>
    <RouterView />
  </main>
</template>

<style scoped>


main {
  width: 100%;
  max-width: 720px;
  padding: 40px 20px;
  display: flex;
  justify-content: center;
}
</style>
