import { createTicket as mockCreateTicket, getTickets as mockGetTickets } from './mockApplicaions.js'

const USE_MOCK = false
const baseUrl = import.meta.env.VITE_API_BASE_URL

async function read({ ok, status, data }) {
  if (!ok) {
    const messages = {
      400: 'Некорректные данные запроса. Проверьте введённые значения.',
      500: 'Внутренняя ошибка сервера. Повторите попытку позже.',
    }

    const message = messages[status] ?? `HTTP ${status}`
    const error = new Error(message)
    error.status = status
    throw error
  }

  if (data === null) {
    throw new Error('Сервер вернул пустой или некорректный ответ.')
  }

  return data
}

async function request(url, options) {
  let response

  try {
    response = await fetch(url, options)
  } catch (cause) {
    throw new Error(
      'Не удалось связаться с сервером. Проверьте подключение к интернету и повторите попытку.',
      { cause },
    )
  }

  const data = await response.json().catch(() => null)

  return { ok: response.ok, status: response.status, data }
}

export async function getTickets() {
  const response = USE_MOCK
    ? await mockGetTickets()
    : await request(`${baseUrl}/api/applications`)

  return read(response)
}

export async function createTicket(body) {
  const response = USE_MOCK
    ? await mockCreateTicket(body)
    : await request(`${baseUrl}/api/applications`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
      })

  return read(response)
}
