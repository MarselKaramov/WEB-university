ФИО: Карамов Марсель Айратович  
Тема: Платформа автоматизации HR-процессов  
Группа: ТРИС-3-23  
Стек: Vue 3 + Vite · ASP.NET Core 10 · PostgreSQL · EF Core  
Срок сдачи ЛР12 (ТРИС-3-23): 19.12.2026

## Версии (локальная разработка)

| Компонент | Версия |
| --- | --- |
| Node.js | 22+ (для Vite 7) |
| .NET SDK | 10.0.x |
| EF Core tools | 10.0.16 (`dotnet ef`) |
| PostgreSQL | 14+ (порт по умолчанию 5432) |

Порты стенда: **Vue** `http://127.0.0.1:5173`, **API** `http://localhost:5000`, **PostgreSQL** — из строки подключения.

## Быстрый старт

### 1. База данных

```bash
createdb -U postgres course_applications
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_applications;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Key" "учебная-строка-не-короче-32-символов-для-подписи-jwt"
dotnet ef database update
```

Пароли и строка подключения **только в user-secrets**, не в Git. Схема: `db/schema.sql`, пример данных: `db/seed.sql`. Таблица заявок — `applications`.

### 2. Backend

```bash
cd backend
dotnet restore
dotnet run
```

- Swagger: http://localhost:5000/swagger  
- `/health` — liveness процесса, не проверка БД.

### 3. Frontend

```bash
cd frontend
npm install
cp .env.example .env
npm run dev
```

Открыть http://127.0.0.1:5173  

Режим ЛР12: `VITE_USE_MOCK=false`, запросы идут на API (прокси Vite `/api` → `localhost:5000` или `VITE_API_BASE_URL`). После смены `.env` перезапустите `npm run dev`. В DevTools → Network должны быть вызовы `/api/...` с ответами 200/201.

### CORS

На API разрешены origin: `http://127.0.0.1:5173`, `http://localhost:5173`. Вход — **JWT** в заголовке `Authorization: Bearer …`, cookie не используется.

## Учебные учётки

Пароль у всех: `Passw0rd!` (в БД — hash ASP.NET Identity).

| Логин | Роль | Для сценария ЛР12 |
| --- | --- | --- |
| `ivanova` | Руководитель подразделения | создаёт заявку |
| `petrova` | Руководитель HR | назначает исполнителя |
| `sidorov` | HR-специалист | меняет статус **своей** назначенной заявки |
| `orlov` | HR-специалист | запасной исполнитель (id 5 при чистом seed) |
| `kozlov` | Технический специалист | только назначение |

Матрица прав: `docs/role-matrix.md`.

## Проверочный сценарий (ЛР12)

Пройти **без правок SQL вручную**. Записать один `id` и `number` — они должны совпасть в UI, Network и PostgreSQL.

1. Войти как **ivanova** → «Создание заявки» → тема, должность из списка, описание → «Создать» → в списке новая строка, статус `New`.
2. Выйти → войти **petrova** → открыть эту заявку → выбрать исполнителя **Сидоров Павел** → «Назначить» (статус можно не трогать).
3. Выйти → войти **sidorov** → та же заявка → статус `InProgress` → «Сменить статус».
4. В Network: `POST /api/applications` (201), `PATCH …/assignee`, `PATCH …/status` с тем же `id`.
5. В SQL:

```sql
SELECT a.id, a.number, a.title, s.code AS status, a.assignee_user_id
FROM applications AS a
JOIN application_statuses AS s ON s.id = a.status_id
WHERE a.id = /* ваш id */;
```

6. Остановить API (`Ctrl+C`), снова `dotnet run` → в UI список и карточка с тем же `id` и данными.

Три критерия приёмки из ТЗ: `docs/acceptance-check.md`.  
Известные ограничения: `docs/known-defects.md`.

### ЛР13 · предзащита

- Чеклист сдачи и демо 7 мин: `docs/predefense-check.md`
- Отчёт и дефекты: `docs/reports/lab13/lab-13.md`
- Записка (markdown): `docs/kursovaya-zapiska.md`
- Отчёт ЛР12: `docs/reports/lab-12.md`

## API (кратко)

| Метод и путь | Успех |
| --- | --- |
| `POST /api/auth/login` | 200 + token |
| `POST /api/applications` | 201 (`DepartmentHead`) |
| `GET /api/applications` | 200 |
| `GET /api/applications/{id}` | 200 / 404 |
| `GET /api/posts` | 200 (справочник должностей) |
| `GET /api/users` | 200 |
| `GET /api/users/me` | 200, профиль и число назначенных заявок |
| `PATCH /api/applications/{id}/assignee` | 200, тело `{ "assigneeUserId": … }`; себя назначить нельзя — **400** |
| `PATCH /api/applications/{id}/status` | 200; в `InProgress` без исполнителя — **409** |

При создании: `title` (5–80), `post_id`, `description` (10–500). Коллекция: `docs/api-collection/applications.postman_collection.json`.

## Структура репозитория

```text
├── README.md
├── frontend/          # Vue 3, .env.example
├── backend/           # API, Migrations/, Program.cs
├── db/                # schema.sql, seed.sql, queries.sql
└── docs/
    ├── acceptance-check.md
    ├── known-defects.md
    ├── predefense-check.md
    ├── kursovaya-zapiska.md
    ├── role-matrix.md
    └── reports/       # lab-12.md, lab13/lab-13.md
```

Не коммитить: `.env`, `node_modules`, `bin/`, `obj/`, дампы БД.