# Отчёт · Лабораторная работа 12

Сквозная сборка: Vue на `http://127.0.0.1:5173`, API на `http://localhost:5000`, PostgreSQL `course_applications`.

## Чеклист методички

| Пункт | Статус |
| --- | --- |
| Структура репозитория (`README`, `frontend/`, `backend/Migrations/`, `db/`, `docs/`) | да |
| Mock отключён, запросы на API | да (`VITE_USE_MOCK=false`, прокси `/api` → 5000) |
| CORS для 5173 | да (`Program.cs`) |
| Сценарий: вход → создание → назначение → второй вход → `InProgress` | да (см. ниже) |
| Один `id` в UI, Network, SQL | заполнить на сдаче |
| Рестарт API, запись на месте | да (НФТ-1, EF + Postgres) |
| README как поставка | да |
| `docs/acceptance-check.md`, `docs/known-defects.md` | да |

## Три критерия из ТЗ

1. **Создать** — `ivanova` / `Passw0rd!`, форма «Создание заявки», должность из списка → `New`, свой `number`.
2. **Назначить** — `petrova` / `Passw0rd!`, карточка заявки, исполнитель `Сидоров Павел` → PATCH assignee 200.
3. **В работу** — выйти, `sidorov` / `Passw0rd!`, та же карточка, статус `InProgress` → PATCH status 200; под `ivanova` смена статуса этой заявки недоступна (403).

## Доказательство одного id (шаблон для сдачи)

| Поле | Значение |
| --- | --- |
| id | ______ |
| number | ______ |

| Где | Что показать |
| --- | --- |
| UI | Карточка `/list/{id}` — id, number, статус |
| Network | `POST /api/applications` → 201, тот же `id` в JSON |
| SQL | `SELECT id, number, title, status, assignee_user_id FROM applications WHERE id = …` |
| После рестарта | `GET /api/applications/{id}` — те же поля |

## Команды стенда

```bash
cd backend
dotnet ef database update
dotnet run
```

```bash
cd frontend
npm install
cp .env.example .env   # при необходимости
npm run dev
```

Секреты (не в Git): `ConnectionStrings:Default`, `Jwt:Key` (≥ 32 символов).