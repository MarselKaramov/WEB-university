# Отчёт · Лабораторная работа 8

Данные заявок хранятся в памяти. После перезапуска сервера список пуст.

## Проверенные ответы

| Запрос | Код |
| --- | --- |
| `GET /api/applications` на пустом списке | 200, `[]` |
| `POST /api/applications` | 201, есть `id`, `number`, `status: "New"`, `assigneeUserId: null` |
| `POST` с заголовком из трёх символов | 400 |
| `GET /api/applications/999999` | 404 |
| `PATCH /status` со статусом `InProgress` без HR | 409 |
| `PATCH /assignee`, затем `PATCH /status` | 200 и 200 |

`DELETE` нет.

## Учебный сбой

Исключение вызывалось после успешной проверки полей и затем убрано.

Строка лога сервера:

```text
fail: backend.Services.ApplicationService[0]
      CreateApplication failed; postId=2; error=InvalidOperationException
```

Ответ клиенту:

```json
{"title":"Внутренняя ошибка сервера","status":500,"detail":"Повторите попытку позже."}
```

В ответе нет stack trace, путей, тела запроса и секретов.
