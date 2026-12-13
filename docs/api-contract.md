Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Карамов Марсель Айратович · Группа: ТРИС-3-23 · Дата: 26.09.2026

# Обязательный минимум: пять операций

Статусы только `New`, `InProgress`, `Closed`, `Cancelled`. В `InProgress` нельзя перейти, пока не заполнен `assigneeUserId`: это `409`.

| № | Метод | Путь | Тело | Успех | Ошибка |
| - | ----- | ---- | ---- | ----- | ------ |
| 1 | POST | /api/applications | title, post_id, description | 201, id, number, status: New, assigneeUserId: null | 400 |
| 2 | GET | /api/applications | — | 200, массив или [] | — |
| 3 | GET | /api/applications/{id} | — | 200, объект заявки | 404 |
| 4 | PATCH | /api/applications/{id}/assignee | assigneeUserId | 200, обновлённая заявка | 400, 404 |
| 5 | PATCH | /api/applications/{id}/status | status | 200, обновлённая заявка | 400, 404, 409 |
