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
header {
  width: 100%;
  background: var(--surface);
  border-bottom: 1px solid var(--border);
  box-shadow: var(--shadow);
}

nav {
  max-width: 720px;
  margin: 0 auto;
  padding: 14px 20px;
  display: flex;
  justify-content: center;
  gap: 8px;
  flex-wrap: wrap;
}

nav a {
  padding: 8px 14px;
  color: var(--text-muted);
  text-decoration: none;
  font-weight: 500;
  border-radius: var(--radius);
}

nav a:hover {
  color: var(--primary);
  background: var(--bg-accent);
}

nav a.router-link-active {
  color: var(--primary);
  background: var(--bg-accent);
  font-weight: 600;
}

main {
  width: 100%;
  max-width: 720px;
  padding: 40px 20px;
  display: flex;
  justify-content: center;
}
</style>
