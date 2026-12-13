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
  max-width: 1080px;
  padding: 24px 20px;
  display: flex;
  justify-content: center;
}
</style>
