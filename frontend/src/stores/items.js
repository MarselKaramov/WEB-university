import { defineStore } from 'pinia'
import { ref } from 'vue'

import {
  assignTicket,
  changeStatus,
  createTicket,
  getTicket,
  getTickets,
  getPosts,
  getUsers,
} from '@/api/applications'

export const useItemsStore = defineStore('items', () => {
  const items = ref([])
  const posts = ref([])
  const users = ref([])
  const current = ref(null)
  const loading = ref(false)
  const error = ref('')

  function putItem(item) {
    const index = items.value.findIndex((row) => row.id === item.id)

    if (index >= 0) {
      items.value[index] = item
    } else {
      items.value.push(item)
    }

    if (current.value?.id === item.id) {
      current.value = item
    }
  }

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

  async function loadUsers() {
    if (users.value.length > 0) {
      return
    }

    users.value = await getUsers()
  }

  async function loadPosts() {
    if (posts.value.length > 0) {
      return
    }

    posts.value = await getPosts()
  }

  async function loadItem(id) {
    loading.value = true
    error.value = ''
    current.value = null

    try {
      await Promise.all([loadUsers(), loadPosts()])
      current.value = await getTicket(id)
    } catch (e) {
      error.value = e.message
    } finally {
      loading.value = false
    }
  }

  async function addItem(body) {
    const created = await createTicket(body)
    items.value.push(created)
    return created
  }

  async function assignItem(id, assigneeUserId) {
    const updated = await assignTicket(id, assigneeUserId)
    putItem(updated)
    return updated
  }

  async function changeItemStatus(id, status) {
    const updated = await changeStatus(id, status)
    putItem(updated)
    return updated
  }

  return {
    items,
    posts,
    users,
    current,
    loading,
    error,
    loadItems,
    loadPosts,
    loadItem,
    addItem,
    assignItem,
    changeItemStatus,
  }
})
