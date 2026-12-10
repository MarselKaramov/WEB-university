ФИО: Карамов Марсель Айратович 
Тема: Платформа автоматизации HR-процессов
Группа: ТРИС-3-23 
Стек: Vue 3 + ASP.NET Core + PostgreSQL 
Статус темы: жду утверждения

## Frontend

```bash
cd frontend
npm install
npm run dev
```

Открыть адрес Vite, обычно http://localhost:5173

## Backend

```bash
cd backend
dotnet restore
dotnet run
```

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger (страница интерфейса: http://localhost:5000/swagger/index.html)
- API пока хранит заявки в памяти: после перезапуска сервера они пропадают. К PostgreSQL код ещё не подключён.
- `/health` проверяет только доступность процесса (`liveness`), а не создание заявки.

## База данных

Учебная база `course_applications`. Пароль вводится при подключении и в репозиторий не записывается. Повторный запуск `schema.sql` удаляет и создаёт таблицы этой работы заново, затем нужен `seed.sql`.

```bash
createdb -U postgres course_applications
psql -U postgres -d course_applications -f db/schema.sql
psql -U postgres -d course_applications -f db/seed.sql
psql -U postgres -d course_applications -f db/queries.sql
```

Если `psql` не находится, он лежит в `C:\Program Files\PostgreSQL\18\bin`. Данные в PostgreSQL остаются после перезапуска службы.

Имена маршрутов: заявка `/api/applications`, должность `postId`, исполнитель `hrId`.

| Метод и путь | Успех |
| --- | --- |
| `POST /api/applications` | 201, статус `New`, `hrId` пустой |
| `GET /api/applications` | 200, пустой список — `[]` |
| `GET /api/applications/{id}` | 200 |
| `PATCH /api/applications/{id}/hr` | 200, тело `{ "hrId": 5 }` |
| `PATCH /api/applications/{id}/status` | 200, тело `{ "status": "InProgress" }` |

При создании клиент передаёт только `title` (5–80), `postId` (целое больше нуля) и `description` (10–500). `id`, `number` и `status` задаёт сервер. В `InProgress` нельзя перейти, пока не назначен HR: это `409`. Коллекция запросов: `docs/api-collection/applications.postman_collection.json`.
