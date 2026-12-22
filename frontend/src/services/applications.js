import { baseUrl, jsonOptions, request } from '@/services/http'

export async function getTickets() {
  return request(`${baseUrl}/api/applications`)
}

export async function getTicket(id) {
  return request(`${baseUrl}/api/applications/${id}`)
}

export async function createTicket(body) {
  return request(`${baseUrl}/api/applications`, jsonOptions('POST', body))
}

export async function assignTicket(id, assigneeUserId) {
  return request(
    `${baseUrl}/api/applications/${id}/assignee`,
    jsonOptions('PATCH', { assigneeUserId }),
  )
}

export async function getUsers() {
  return request(`${baseUrl}/api/users`)
}

export async function getProfile() {
  return request(`${baseUrl}/api/users/me`)
}

export async function getPosts() {
  return request(`${baseUrl}/api/posts`)
}

export async function changeStatus(id, status) {
  return request(
    `${baseUrl}/api/applications/${id}/status`,
    jsonOptions('PATCH', { status }),
  )
}
