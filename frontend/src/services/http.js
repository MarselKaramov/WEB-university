const baseUrl = (import.meta.env.VITE_API_BASE_URL || '').replace(/\/$/, '')
const tokenKey = 'token'
let memoryToken = sessionStorage.getItem(tokenKey) ?? ''

export function getToken() {
  return memoryToken
}

export function setToken(token) {
  memoryToken = token || ''
  if (memoryToken) {
    sessionStorage.setItem(tokenKey, memoryToken)
  } else {
    sessionStorage.removeItem(tokenKey)
  }
}

function messageFrom(status, data) {
  if (typeof data?.message === 'string' && data.message) {
    return data.message
  }

  if (typeof data?.detail === 'string' && data.detail) {
    return data.detail
  }

  const messages = {
    400: 'Некорректные данные запроса. Проверьте введённые значения.',
    401: 'Нужно войти.',
    403: 'Недостаточно прав для этого действия.',
    404: 'Заявка не найдена',
    409: 'Конфликт. Проверьте исполнителя и статус.',
    500: 'Внутренняя ошибка сервера. Повторите попытку позже.',
  }

  return messages[status] ?? `HTTP ${status}`
}

function dropSession() {
  setToken('')
  sessionStorage.removeItem('user')
}

async function read({ ok, status, data, url }) {
  const isLogin = String(url).includes('/api/auth/login')

  if (status === 401 && !isLogin) {
    dropSession()
    if (window.location.pathname !== '/login') {
      window.location.assign('/login')
    }
  }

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

export async function request(url, options = {}) {
  const headers = { ...(options.headers ?? {}) }
  const skipAuth = Boolean(options.skipAuth)
  const token = getToken()
  if (token && !skipAuth) {
    headers.Authorization = `Bearer ${token}`
  }

  const fetchOptions = { method: options.method, headers, body: options.body }
  let response

  try {
    response = await fetch(url, fetchOptions)
  } catch (cause) {
    throw new Error(
      'Не удалось связаться с сервером. Проверьте, что API запущен, и повторите попытку.',
      { cause },
    )
  }

  const data = await response.json().catch(() => null)
  return read({ ok: response.ok, status: response.status, data, url })
}

export function jsonOptions(method, body, extra = {}) {
  return {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
    ...extra,
  }
}

export { baseUrl }
