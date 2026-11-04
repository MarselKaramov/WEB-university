import { defineStore } from 'pinia'
import { ref } from 'vue'

import { createTicket, getTickets } from '@/api/applications'

export const useItemsStore = defineStore('items', () => {
  const items = ref([])
  const loading = ref(false)
  const error = ref('')

  async function loadItems() {
    loading.value = true
    error.value = ''

    try {
      items.value = await getTickets()
    } catch (e) {
      items.value = []
      error.value = e.message
    } finally {
      loading.value = false
    }
  }

  async function addItem(body) {
    const created = await createTicket(body)
    items.value.push(created)
  }

  return { items, loading, error, loadItems, addItem }
})
