const baseUrl = import.meta.env.VITE_API_BASE_URL

function messageFrom(status, data) {
  if (typeof data?.message === 'string' && data.message) {
    return data.message
  }

  if (typeof data?.detail === 'string' && data.detail) {
    return data.detail
  }

  const messages = {
    400: 'Некорректные данные запроса. Проверьте введённые значения.',
    404: 'Заявка не найдена',
    409: 'Конфликт. Проверьте исполнителя и статус.',
    500: 'Внутренняя ошибка сервера. Повторите попытку позже.',
  }

  return messages[status] ?? `HTTP ${status}`
}

async function read({ ok, status, data }) {
  if (!ok) {
    const error = new Error(messageFrom(status, data))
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

function jsonOptions(method, body) {
  return {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  }
}

export async function getTickets() {
  return read(await request(`${baseUrl}/api/applications`))
}

export async function getTicket(id) {
  return read(await request(`${baseUrl}/api/applications/${id}`))
}

export async function createTicket(body) {
  return read(await request(`${baseUrl}/api/applications`, jsonOptions('POST', body)))
}

export async function assignTicket(id, assigneeUserId) {
  return read(await request(
    `${baseUrl}/api/applications/${id}/assignee`,
    jsonOptions('PATCH', { assigneeUserId }),
  ))
}

export async function getUsers() {
  return read(await request(`${baseUrl}/api/users`))
}

export async function changeStatus(id, status) {
  return read(await request(
    `${baseUrl}/api/applications/${id}/status`,
    jsonOptions('PATCH', { status }),
  ))
}
