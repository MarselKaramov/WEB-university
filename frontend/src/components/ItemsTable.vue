<script setup>
import { storeToRefs } from 'pinia'

import { useItemsStore } from '@/stores/items'

const { items } = storeToRefs(useItemsStore())
</script>

<template>
  <div class="table-wrap">
    <h1>Список заявок</h1>
    <table>
      <thead>
        <tr>
          <th>ID</th>
          <th>Номер заявки</th>
          <th>Заголовок</th>
          <th>Site ID</th>
          <th>Статус</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.id }}</td>
          <td>{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td>{{ item.siteId }}</td>
          <td>{{ item.status }}</td>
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
  overflow-x: auto;
}

h1 {
  margin: 0 0 16px;
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--primary);
  text-align: center;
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
</style>
