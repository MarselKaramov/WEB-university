# Отчёт по лабораторной работе № 13

> Скопировать в `/docs/reports/lab-NN.md` (или сдать по правилам кафедры в DOCX — содержание то же).  
> Общие правила лаб: [`../../README.md`](../../README.md).

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web |
| Студент | Карамов Марсель Айратович |
| Группа | ТРИС-3-23 |
| Дата | 15.12.2026 |
| № ЛР | 13 |
| Тема работы | Предзащита |
| Тема проекта | Платформа автоматизации HR-процессов |

---

## 1. Цель

К концу работы стенд Vue (:5173), API (:5000) и PostgreSQL поднимается по README, три критерия приёмки проходят на одном `id` (создание → назначение → `InProgress`), найденные дефекты закрыты повторной проверкой, демо укладывается в 7 минут. Новых крупных функций нет.

## 2. Что сделали

1. Сверили стенд с `README.md`: JWT, CORS для 5173, mock выключен, миграции EF в `backend/Migrations/`.
2. Закрыли D-01: должности дописывает `EnsurePosts` в `backend/Data/DbSeeder.cs`, список берётся из `GET /api/posts`.
3. Закрыли D-02: форма статуса в `frontend/src/components/ApplicationCard.vue` видна руководителю HR и только назначенному HR-специалисту.
4. Закрыли D-03: маршрут `/new` в `frontend/src/router/router.js` открыт только роли `DepartmentHead`.
5. Повторили прогон на одной заявке: id **13**, number **11**, тема «Требуется DevOps-инженер», исполнитель Иванова Анна (`assigneeUserId` 1). На карточке статус `New`. `PATCH …/13/status` вернул 200.
6. Проверили отказы: нет токена — 401, чужая смена статуса — 403, `InProgress` без исполнителя — 409.
7. Заполнили `docs/predefense-check.md`, `docs/kursovaya-zapiska.md`, `docs/known-defects.md`.

## 3. Доказательство успеха

Один сквозной факт: заявка id 13 создана, на неё назначена Иванова Анна, запрос смены статуса той же заявки ответил 200. На карточке в момент скрина статус `New`.

| Что проверяли | Как (UI / Swagger / SQL / скрин) | Результат |
|---------------|----------------------------------|-----------|
| Создать | `POST /api/applications` | 201 |
| Назначить | Карточка `/list/13` и `PATCH /api/applications/13/assignee` | 200, исполнитель Иванова Анна, `assigneeUserId: 1` |
| Смена статуса | `PATCH /api/applications/13/status` | 200. На карточке статус `New` |
| Та же строка в БД | `SELECT a.id, a.number, a.title, s.code AS status, a.assignee_user_id FROM applications AS a JOIN application_statuses AS s ON s.id = a.status_id WHERE a.id = 13` | сверить с карточкой: number 11, статус `New`, `assignee_user_id` 1 |

`POST /api/applications` → 201.

![Создание заявки, 201](./NetworkCreateApplication.png)

Карточка `/list/13`: id 13, номер 11, должность DevOps-инженер, исполнитель Иванова Анна, статус `New`.

![Карточка заявки 13](./List.png)

`PATCH /api/applications/13/assignee` → 200.

![Назначение исполнителя](./AssigneChange.png)

`PATCH /api/applications/13/status` → 200.

![Смена статуса](./StatusChange.png)

Тело заявки, как на карточке:

```json
{
  "id": 13,
  "number": 11,
  "title": "Требуется DevOps-инженер",
  "description": "Требуется DevOps-инженер для отдела разработки программного обеспечения",
  "post_id": 4,
  "status": "New",
  "assigneeUserId": 1
}
```


## 4. Доказательство ошибки / отказа

| Что сделали неверно / отказ | Ожидание | Факт |
|-----------------------------|----------|------|
| `POST /api/applications` без заголовка `Authorization` | 401 | 401 |
| `ivanova` меняет статус заявки 13 (`PATCH …/status`) | 403, руководитель подразделения статус не меняет | 403 |
| `petrova` ставит `InProgress` заявке без исполнителя | 409, не 500 | 409 |

`POST /api/applications` без включённого Bearer → 401.

![Отказ без входа](./InsomniaUnauthorized.png)


## 5. Что осталось на следующую работу

1. Лично показать демо на 7 минут и отметить пункты в `docs/predefense-check.md`.
2. Загрузить в Moodle архив или ссылку на Git после приёмки.
3. Перенести пояснительную записку из `docs/kursovaya-zapiska.md` в DOCX по правилам кафедры.
4. В таблице списка по-прежнему нет названия должности — это косметика, не блокер предзащиты (`docs/known-defects.md`).

## 6. Запуск (если уже есть код)

Секреты подключения и ключ JWT задаются через `dotnet user-secrets`, в отчёт не входят.

```bash
cd backend
dotnet ef database update
dotnet run
```

```bash
cd frontend
npm install
npm run dev
```

Интерфейс: `http://127.0.0.1:5173`. API: `http://localhost:5000`. Учётки для сценария: `ivanova` (создание), `petrova` (назначение), `sidorov` (статус своей заявки).

---

Подпись студента: __________ дата: 15.12.2026
