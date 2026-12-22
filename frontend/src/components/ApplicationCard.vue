<script setup>
import { computed, ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { storeToRefs } from 'pinia'

import { translate } from '@/helpers/translate'
import { useAuthStore } from '@/stores/auth'
import { useItemsStore } from '@/stores/items'

const statuses = ['New', 'InProgress', 'Closed', 'Cancelled']

const route = useRoute()
const auth = useAuthStore()
const itemsStore = useItemsStore()
const { current, posts, users, loading, error } = storeToRefs(itemsStore)
const canAssign = computed(() => ['HRHead', 'HRSpecialist', 'TechSpecialist'].includes(auth.user?.role ?? ''))
const assignableUsers = computed(() =>
  users.value.filter((user) => user.id !== auth.user?.userId),
)
const canChangeStatus = computed(() => {
  if (auth.user?.role === 'HRHead') {
    return true
  }

  if (auth.user?.role === 'HRSpecialist') {
    return current.value?.assigneeUserId === auth.user?.userId
  }

  return false
})

function userName(id) {
  return users.value.find((user) => user.id === id)?.fullName ?? 'не назначен'
}

const postName = computed(() => {
  const postId = current.value?.postId ?? current.value?.post_id
  if (!postId) {
    return '—'
  }

  return posts.value.find((post) => post.id === postId)?.name ?? `id ${postId}`
})

const assigneeUserId = ref(null)
const status = ref('New')
const formError = ref('')
const pending = ref(false)

const applicationId = computed(() => Number(route.params.id))

watch(
  () => route.params.id,
  (id) => {
    itemsStore.loadItem(Number(id))
  },
  { immediate: true },
)

watch(current, (item) => {
  if (!item) {
    return
  }

  assigneeUserId.value = item.assigneeUserId
  status.value = item.status
})

async function onAssign() {
  formError.value = ''
  pending.value = true

  try {
    await itemsStore.assignItem(applicationId.value, assigneeUserId.value)
  } catch (e) {
    formError.value = e.message
  } finally {
    pending.value = false
  }
}

async function onChangeStatus() {
  formError.value = ''
  pending.value = true

  try {
    await itemsStore.changeItemStatus(applicationId.value, status.value)
  } catch (e) {
    formError.value = e.message
  } finally {
    pending.value = false
  }
}
</script>

<template>
  <div class="card">
    <p class="back">
      <RouterLink to="/list">К списку</RouterLink>
    </p>

    <h1>Заявка</h1>

    <p v-if="loading">Загрузка...</p>
    <p v-else-if="error" class="error">{{ error }}</p>

    <template v-else-if="current">
      <div class="body">
        <dl>
          <div>
            <dt>ID</dt>
            <dd>{{ current.id }}</dd>
          </div>
          <div>
            <dt>Номер</dt>
            <dd>{{ current.number }}</dd>
          </div>
          <div>
            <dt>Тема</dt>
            <dd>{{ current.title }}</dd>
          </div>
          <div>
            <dt>Описание</dt>
            <dd>{{ current.description }}</dd>
          </div>
          <div>
            <dt>Должность</dt>
            <dd>{{ postName }}</dd>
          </div>
          <div>
            <dt>Статус</dt>
            <dd>{{ translate(current.status) }}</dd>
          </div>
          <div>
            <dt>Исполнитель</dt>
            <dd>{{ userName(current.assigneeUserId) }}</dd>
          </div>
        </dl>

        <div class="actions">
          <form v-if="canAssign" @submit.prevent="onAssign">
            <label for="assigneeUserId">Исполнитель</label>
            <select id="assigneeUserId" v-model.number="assigneeUserId">
              <option :value="null" disabled>Выберите пользователя</option>
              <option v-for="user in assignableUsers" :key="user.id" :value="user.id">{{ user.fullName }}</option>
            </select>
            <button type="submit" :disabled="pending">Назначить</button>
          </form>

          <form v-if="canChangeStatus" @submit.prevent="onChangeStatus">
            <label for="status">Статус</label>
            <select id="status" v-model="status">
              <option v-for="item in statuses" :key="item" :value="item">{{ translate(item) }}</option>
            </select>
            <button type="submit" :disabled="pending">Сменить статус</button>
          </form>

          <p v-if="formError" class="error">{{ formError }}</p>
        </div>
      </div>
    </template>
  </div>
</template>

<style scoped>
.card {
  width: 100%;
  padding: 24px 32px;
  display: flex;
  flex-direction: column;
  gap: 16px;
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
}

.body {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.actions {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px 24px;
}

h1 {
  margin: 0;
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--primary);
  text-align: center;
}

.back {
  margin: 0;
}

.back a {
  color: var(--primary);
  text-decoration: none;
}

dl {
  margin: 0;
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 10px 32px;
}

dl > div {
  display: grid;
  grid-template-columns: 120px minmax(0, 1fr);
  gap: 8px;
  min-width: 0;
}

dt {
  color: var(--text-muted);
  font-weight: 500;
}

dd {
  margin: 0;
  overflow-wrap: anywhere;
}

form {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

label {
  font-size: 0.9rem;
  font-weight: 500;
  color: var(--text-muted);
}

select {
  width: 100%;
  padding: 10px 12px;
  border: 1px solid var(--border);
  border-radius: var(--radius);
  outline: none;
  background: #fff;
}

button {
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

.error {
  margin: 0;
  grid-column: 1 / -1;
  color: #b91c1c;
  text-align: center;
}

@media (max-width: 720px) {
  dl,
  .actions {
    grid-template-columns: 1fr;
  }
}
</style>
