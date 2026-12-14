import { baseUrl, jsonOptions, request, setToken } from '@/services/http'

export async function login(login, password) {
  const data = await request(
    `${baseUrl}/api/auth/login`,
    jsonOptions('POST', { login, password }, { skipAuth: true }),
  )
  const token = data.token || data.Token
  if (!token) {
    throw new Error('Сервер не вернул токен.')
  }

  setToken(token)
  return data
}

export function logout() {
  setToken('')
}
