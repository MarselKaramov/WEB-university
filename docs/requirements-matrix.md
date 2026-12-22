# Матрица требований

Обязательный минимум — пять операций. Статусы: `New`, `InProgress`, `Closed`, `Cancelled`.

| № | Требование | Поле или сущность | Запрос | Код |
| - | ---------- | ----------------- | ------ | --- |
| 1 | Создать объект | Application: title, post_id, description | POST /api/applications | 201 / 400 |
| 2 | Получить список | Application | GET /api/applications | 200, пустой список — [] |
| 3 | Получить одну запись | Application.id | GET /api/applications/{id} | 200 / 404 |
| 4 | Назначить одного исполнителя | Application.assigneeUserId | PATCH /api/applications/{id}/assignee | 200 / 400 / 404 |
| 5 | Сменить статус | Application.status_id → application_statuses.code | PATCH /api/applications/{id}/status | 200 / 400 / 404 / 409 |
| 6 | Профиль сотрудника | User + назначенные заявки | GET /api/users/me | 200 / 401 |
