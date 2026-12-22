# Матрица ролей (ЛР11)

Связь: требования ЛР1, пути API `/api/applications`.

## Учебные учётки

| Логин | Роль | Пароль (учебный) |
| --- | --- | --- |
| `ivanova` | Руководитель подразделения (`DepartmentHead`) | `Passw0rd!` |
| `sidorov` | HR-специалист (`HRSpecialist`) | `Passw0rd!` |

В PostgreSQL в `password_hash` лежит hash ASP.NET Identity, не этот текст.

## Матрица «роль × действие»

| Действие | Руководитель подразделения | HR-специалист | Гость (не вошёл) |
| --- | --- | --- | --- |
| `POST /api/applications` создать | да → 201 | нет → 403 | нет → 401 |
| `PATCH /api/applications/{id}/assignee` назначить | нет → 403 | да, кроме себя → иначе 400 | нет → 401 |
| `GET /api/users/me` профиль | да | да | нет → 401 |
| `PATCH /api/applications/{id}/status` своей записи | нет → 403 | да, если он `assigneeUserId` | нет → 401 |
| `PATCH /api/applications/{id}/status` чужой записи | нет → 403 | нет → 403 | нет → 401 |
| `GET /api/applications` список | да | да | нет → 401 |

Руководитель HR-отдела (`HRHead`) по ТЗ назначает и меняет статус любой заявки. Технический специалист назначает, статус не меняет. Эти роли в seed есть, для сдачи ЛР11 достаточно двух учёток выше.

## Доказательства на сдаче

| Проверка | Ожидание |
| --- | --- |
| POST без `Authorization` | 401 |
| `sidorov` создаёт заявку | 403 |
| `sidorov` меняет статус чужой заявки | 403 |
| Описание `{{ description }}` со `<script>alert(1)</script>` | текст, без `alert` |
| Столбец `password_hash` | hash Identity, не `Passw0rd!` |
