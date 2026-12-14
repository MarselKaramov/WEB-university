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
- Заявки хранятся в PostgreSQL. Перед первым запуском нужна строка подключения в user-secrets и применённая миграция, см. раздел «База данных».
- Вход — учебный JWT в заголовке `Authorization`. Cookie не используется.
- Учебные учётки: `ivanova` / `Passw0rd!` (руководитель подразделения, создаёт заявки), `sidorov` / `Passw0rd!` (HR-специалист, назначает и меняет статус своих). Пароли в базе — hash Identity, не этот текст.
- Ключ JWT тоже в user-secrets: `dotnet user-secrets set "Jwt:Key" "учебная-строка-не-короче-32-символов"`.
- `/health` проверяет только доступность процесса (`liveness`), а не создание заявки.

## База данных

Учебная база `course_applications`. Пароль только в user-secrets, в репозиторий он не записывается. Таблицы создаёт миграция EF Core. `db/schema.sql` остаётся справочником той же схемы с ЛР9.

```bash
createdb -U postgres course_applications
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_applications;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
```

При старте API, если справочники пустые, сервер добавляет роли, подразделения, должности и пользователей. Пароли учебных учёток хэшируются библиотекой Identity (`Passw0rd!`). Пользователь `orlov` (id 5 при чистом seed) нужен примеру назначения.

Имена маршрутов: заявка `/api/applications`, должность `post_id`, исполнитель `assigneeUserId`.

Обязательные пять операций:

| Метод и путь | Успех |
| --- | --- |
| `POST /api/applications` | 201, статус `New`, `assigneeUserId` пустой |
| `GET /api/applications` | 200, пустой список — `[]` |
| `GET /api/applications/{id}` | 200 |
| `PATCH /api/applications/{id}/assignee` | 200, тело `{ "assigneeUserId": 5 }` |
| `PATCH /api/applications/{id}/status` | 200, тело `{ "status": "InProgress" }` |

При создании клиент передаёт только `title` (5–80), `post_id` (целое больше нуля) и `description` (10–500). `id`, `number` и `status` задаёт сервер. В `InProgress` нельзя перейти, пока не назначен исполнитель: это `409`. Коллекция: `docs/api-collection/applications.postman_collection.json`, базовый URL `http://localhost:5000`.
