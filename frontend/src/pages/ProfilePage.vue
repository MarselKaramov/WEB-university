<script setup>
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'

import { getProfile } from '@/api/applications'
import { translate } from '@/helpers/translate'

const profile = ref(null)
const loading = ref(true)
const error = ref('')

onMounted(async () => {
  try {
    profile.value = await getProfile()
  } catch (e) {
    error.value = e.message
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div class="profile">
    <h1>Профиль сотрудника</h1>

    <p v-if="loading">Загрузка...</p>
    <p v-else-if="error" class="error">{{ error }}</p>

    <template v-else-if="profile">
      <dl>
        <div>
          <dt>ФИО</dt>
          <dd>{{ profile.fullName }}</dd>
        </div>
        <div>
          <dt>Логин</dt>
          <dd>{{ profile.login }}</dd>
        </div>
        <div>
          <dt>Роль</dt>
          <dd>{{ profile.roleName }}</dd>
        </div>
        <div>
          <dt>Подразделение</dt>
          <dd>{{ profile.departmentName }}</dd>
        </div>
        <div>
          <dt>Назначено работ</dt>
          <dd>{{ profile.assignedCount }}</dd>
        </div>
      </dl>

      <h2>Заявки, где вы исполнитель</h2>
      <p v-if="profile.applications.length === 0">На вас пока нет заявок</p>
      <table v-else>
        <thead>
          <tr>
            <th>ID</th>
            <th>Номер</th>
            <th>Тема</th>
            <th>Статус</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in profile.applications" :key="item.id">
            <td>{{ item.id }}</td>
            <td>{{ item.number }}</td>
            <td>{{ item.title }}</td>
            <td>{{ translate(item.status) }}</td>
            <td>
              <RouterLink :to="`/list/${item.id}`">Открыть</RouterLink>
            </td>
          </tr>
        </tbody>
      </table>
    </template>
  </div>
</template>

<style scoped>
.profile {
  width: 100%;
  padding: 28px;
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
}

h1,
h2 {
  margin: 0 0 16px;
  color: var(--primary);
  text-align: center;
}

h2 {
  margin-top: 24px;
  font-size: 1.15rem;
}

dl {
  margin: 0;
  display: grid;
  gap: 10px;
}

dl > div {
  display: grid;
  grid-template-columns: 160px minmax(0, 1fr);
  gap: 8px;
}

dt {
  color: var(--text-muted);
  font-weight: 500;
}

dd {
  margin: 0;
}

table {
  width: 100%;
  border-collapse: collapse;
}

th,
td {
  padding: 10px 12px;
  border: 1px solid var(--border);
  text-align: left;
}

th {
  color: #fff;
  font-weight: 600;
  background: var(--primary);
}

a {
  color: var(--primary);
  font-weight: 600;
  text-decoration: none;
}

.error {
  color: #b91c1c;
  text-align: center;
}
</style>
