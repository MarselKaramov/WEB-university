<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

import { useItemsStore } from '@/stores/items'

const router = useRouter()
const itemsStore = useItemsStore()

const form = ref({
  title: '',
  post_id: null,
  description: '',
})

const error = ref('')
const pending = ref(false)

async function onCreate() {
  const title = form.value.title.trim()
  const post_id = form.value.post_id
  const description = form.value.description

  if (title.length < 5 || title.length > 80) {
    error.value = 'Длина темы должна быть от 5 до 80 символов'
    return
  }

  if (!Number.isInteger(post_id) || post_id <= 0) {
    error.value = 'post_id должен быть целым числом больше нуля'
    return
  }

  if (description.length < 10 || description.length > 500) {
    error.value = 'Длина описания должна быть от 10 до 500 символов'
    return
  }

  error.value = ''
  pending.value = true

  try {
    await itemsStore.addItem({ title, post_id, description })
    form.value = { title: '', post_id: null, description: '' }
    router.push('/list')
  } catch (e) {
    error.value = e.message
  } finally {
    pending.value = false
  }
}
</script>

<template>
  <form @submit.prevent="onCreate">
    <h1>Создание заявки</h1>

    <label for="title">Тема, 5–80 символов</label>
    <input id="title" v-model="form.title" autofocus>

    <label for="post_id">Должность, post_id</label>
    <input id="post_id" v-model.number="form.post_id" type="number">

    <label for="description">Описание, 10–500 символов</label>
    <textarea id="description" v-model="form.description"></textarea>

    <p v-if="error" class="error">{{ error }}</p>

    <button type="submit" :disabled="pending">Создать</button>
  </form>
</template>

<style scoped>
form {
  width: 100%;
  max-width: 480px;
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

input,
textarea {
  margin-bottom: 8px;
  padding: 10px 12px;
  border: 1px solid var(--border);
  border-radius: var(--radius);
  outline: none;
  background: #fff;
}

input:focus,
textarea:focus {
  border-color: var(--primary);
}

textarea {
  min-height: 100px;
  resize: vertical;
}

.error {
  margin: 0;
  color: #b91c1c;
  font-size: 0.9rem;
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
