<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const auth = useAuthStore()

const loginName = ref('')
const password = ref('')
const error = ref('')
const pending = ref(false)

async function onSubmit() {
  const name = loginName.value.trim()
  const pass = password.value

  if (!name || !pass) {
    error.value = 'Введите логин и пароль'
    return
  }

  error.value = ''
  pending.value = true

  try {
    await auth.login(name, pass)
    await router.replace('/list')
  } catch (e) {
    error.value = e.message || 'Не удалось войти'
  } finally {
    pending.value = false
  }
}
</script>

<template>
  <form @submit.prevent="onSubmit">
    <h1>Вход</h1>

    <label for="login">Логин</label>
    <input id="login" v-model="loginName" name="login" autocomplete="username" autofocus>

    <label for="pass">Пароль</label>
    <input id="pass" v-model="password" name="pass" type="password" autocomplete="current-password">

    <p v-if="error" class="error">{{ error }}</p>

    <button type="submit" :disabled="pending">{{ pending ? 'Вход…' : 'Войти' }}</button>
  </form>
</template>

<style scoped>
form {
  width: 100%;
  max-width: 400px;
  padding: 28px;
  display: flex;
  flex-direction: column;
  gap: 8px;
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
}

h1 {
  margin: 0 0 12px;
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--primary);
  text-align: center;
}

label {
  font-size: 0.9rem;
  font-weight: 500;
  color: var(--text-muted);
}

input {
  margin-bottom: 8px;
  padding: 10px 12px;
  border: 1px solid var(--border);
  border-radius: var(--radius);
  outline: none;
  background: #fff;
}

input:focus {
  border-color: var(--primary);
}

.error {
  margin: 0;
  color: #b91c1c;
}

button {
  margin-top: 8px;
  padding: 10px 14px;
  color: #fff;
  font-weight: 600;
  background: var(--primary);
  border: none;
  border-radius: var(--radius);
  cursor: pointer;
}

button:hover {
  background: var(--primary-hover);
}

button:disabled {
  opacity: 0.6;
  cursor: default;
}
</style>
