import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useItemsStore = defineStore('items', () => {
  const items = ref([
    { id: 1, number: 'A-1', title: 'Насос не запускается', status: 'New', description: '' },
    { id: 2, number: 'A-2', title: 'Проверить вентиль', status: 'InProgress', description: '' },
  ])

  function addItem({ title, description }) {
    const nextId = items.value.length
      ? Math.max(...items.value.map((item) => item.id)) + 1
      : 1

    items.value.push({
      id: nextId,
      number: `A-${nextId}`,
      title,
      description,
      status: 'New',
    })
  }

  return { items, addItem }
})
