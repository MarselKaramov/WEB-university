import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useItemsStore = defineStore('items', () => {
  const items = ref([
    { id: 1, number: 'A-101', title: 'Насос не запускается', siteId: 2, status: 'New' },
    { id: 2, number: 'A-102', title: 'Проверить вентиль', siteId: 1, status: 'InProgress' },
  ])

  return { items }
})
