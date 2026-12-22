<script setup>
import { storeToRefs } from 'pinia'
import { onMounted } from 'vue'
import { RouterLink } from 'vue-router'
import { translate } from '@/helpers/translate'

import { useItemsStore } from '@/stores/items'

const itemsStore = useItemsStore()
const { items, loading, error } = storeToRefs(itemsStore)

onMounted(() => {
  itemsStore.loadItems()
})
</script>

<template>
  <div class="table-wrap">
    <h1>Список заявок</h1>

    <p v-if="loading">Загрузка...</p>
    <p v-else-if="error" class="error">{{ error }}</p>
    <p v-else-if="items.length === 0">Заявок пока нет</p>

    <table v-else>
      <thead>
        <tr>
          <th>ID</th>
          <th>Номер заявки</th>
          <th>Заголовок</th>
          <th>Статус</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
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
  </div>
</template>

<style scoped>
.table-wrap {
  width: 100%;
  padding: 28px;
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  overflow: visible;
}

h1 {
  margin: 0 0 16px;
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--primary);
  text-align: center;
}

p {
  margin: 0;
  text-align: center;
}

.error {
  color: #b91c1c;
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

td {
  color: var(--text);
  background: #fff;
}

tbody tr:nth-child(even) td {
  background: var(--bg);
}

a {
  color: var(--primary);
  font-weight: 600;
  text-decoration: none;
}
</style>
