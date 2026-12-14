# Отчёт · Лабораторная работа 11

Вход — учебный JWT в заголовке `Authorization: Bearer …`. Cookie-сессию не использовали. Ключ подписи `Jwt:Key` лежит в user-secrets.

Учебные учётки: `ivanova` / `Passw0rd!` (создаёт), `sidorov` / `Passw0rd!` (исполняет свои). Пароль хэширует `PasswordHasher<User>` из ASP.NET Identity. В таблице не plaintext и не Base64.

## Чеклист методички

| Проверка | Результат |
| --- | --- |
| POST без входа | 401 |
| вошедший без нужной роли (`sidorov` на POST) | 403 |
| исполнитель меняет чужую запись | 403 |
| правильный пользователь выполняет действие | 201 / 200 |
| пароль в таблице | hash Identity |
| `<script>alert(1)</script>` в описании | текст через `{{ current.description }}`, без `v-html` |

Матрица: `docs/role-matrix.md`. Экран `/login` — `frontend/src/views/LoginView.vue`, клиент API — `frontend/src/services/`.
