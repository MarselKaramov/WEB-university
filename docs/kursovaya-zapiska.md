# Пояснительная записка курсовой работы

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 |
| Студент / группа | Карамов Марсель Айратович / ТРИС-3-23 |
| Тема | Платформа автоматизации HR-процессов |
| Руководитель | |
| Год | 2026/2027 |

---

## 1. Анализ и требования

Заказчик — подразделение «Ланит-bpm». Процесс — приём сотрудника: от потребности в человеке на должности до закрытия заявки. Сейчас заявки идут в чатах и по почте, теряются статус и исполнитель. Система заменяет переписку одной записью: автор, должность из справочника, статус и назначенный исполнитель.

Роли MVP: руководитель подразделения создаёт заявку; руководитель HR и HR-специалист назначают исполнителя; статус меняют руководитель HR (любая заявка) и назначенный HR-специалист (только своя); технический специалист назначает, статус не меняет. В семестре: заявка, справочник должностей, назначение, смена статуса, экраны входа, списка и создания, PostgreSQL. Запас ВКР: мобильное приложение, поиск кандидатов, интеграция с 1С, KPI.

ТЗ: `/docs/lab-01-requirements.md`. Заявка на тему: `/docs/project-proposal.md`.

Три обязательных критерия приёмки:

1. **Создать.** Дано: вошёл руководитель подразделения (`ivanova`). Когда: заполнил тему, должность и описание и нажал «Создать». Тогда: запись со статусом `New` и человеческим номером `number`.
2. **Назначить.** Дано: вошёл руководитель HR (`petrova`), заявка в `New`. Когда: выбрал исполнителя отдельным действием. Тогда: у записи есть `assigneeUserId`, статус можно не менять.
3. **В работу.** Дано: вошёл назначенный HR-специалист (`sidorov`). Когда: перевёл свою заявку в `InProgress`. Тогда: статус «в работе»; чужой логин ту же запись не двигает (403).

**Артефакты:** `/docs/lab-01-requirements.md`, `/docs/project-proposal.md`, `/docs/acceptance-check.md`.

## 2. Проектирование и архитектура

Три узла: Vue (`http://127.0.0.1:5173`) → ASP.NET Core (`http://localhost:5000`) → PostgreSQL. Это архитектура web-ИС семестра: браузер рисует экраны и шлёт JSON, API проверяет права и пишет в базу, PostgreSQL хранит данные и недоступна из браузера.

ER: `roles`, `departments`, `posts`, `application_statuses`, `users`, `applications`. Первичные ключи — `id`. Заявка ссылается на должность (`post_id`), подразделение, статус (`status_id`), автора и необязательного исполнителя (`assignee_user_id`). Четыре статуса: `New`, `InProgress`, `Closed`, `Cancelled`. Назначение исполнителя — отдельное поле и отдельный запрос, не смена статуса. Себя назначить нельзя. В `InProgress` нельзя перейти, пока исполнитель пуст (409).

REST своей темы: `/api/applications` (список, одна запись, создание), `/api/applications/{id}/assignee`, `/api/applications/{id}/status`, вход `/api/auth/login`, справочники `/api/posts` и `/api/users`, профиль `/api/users/me`.

**Артефакты:** `/docs/architecture.md`, `/docs/data-model.md` (ER), `/docs/api-contract.md`, `/docs/requirements-matrix.md`.

## 3. Клиентская часть (UI)

Стек: Vue 3 + Vite, JavaScript, vue-router, Pinia. Запросы — `fetch` в `frontend/src/services/http.js` с заголовком `Authorization: Bearer`. Mock отключён: `VITE_USE_MOCK=false`, прокси `/api` на порт 5000.

Экраны: вход (`/login`, `frontend/src/views/LoginView.vue`), список (`/list`), создание (`/new`), профиль сотрудника (`/profile`, `frontend/src/pages/ProfilePage.vue`). Карточка заявки `/list/:id` открывается из списка. Статусы на экране показываются по-русски через `frontend/src/helpers/translate.js`. Создание видно только роли `DepartmentHead`; прямой заход на `/new` остальным ролям уводит на список. В селекте исполнителя нет текущего пользователя.

Клиент проверяет длину темы (5–80) и описания (10–500) и обязательный выбор должности. Состояния: загрузка списка и карточки, пустой список, данные, текст ошибки. Разметка формы: `form`, подписи `label` у полей, описание выводится текстом (`{{ }}`), не как HTML.

**Артефакты:** `frontend/src/`, `frontend/.env.example`. Скрины Network — при сдаче (POST 201, PATCH assignee, PATCH status).

## 4. Сервер и программный интерфейс (API)

Контроллеры тонкие: `ApplicationsController` вызывает `ApplicationService`, `AuthController` — вход, `PostsController` и `UsersController` — справочники и профиль `GET /api/users/me`. Тела запросов — DTO (`CreateApplicationRequest`, `AssignRequest`, `ChangeStatusRequest`), ответы — `ApplicationResponse`. Назначение себя исполнителем даёт 400.

Коды: 200 (чтение и PATCH), 201 (создание), 400 (валидация и неизвестная должность), 401 (нет токена), 403 (роль), 404 (нет заявки), 409 (дубль номера или `InProgress` без исполнителя).

Два PATCH: `/api/applications/{id}/assignee` и `/api/applications/{id}/status`. Коллекция ЛР8: `/docs/api-collection/applications.postman_collection.json`.

Успех создания: 201, `status: "New"`, `assigneeUserId: null`, серверные `id` и `number`. Отказ: 400 при короткой теме; 409 при статусе `InProgress` без исполнителя.

**Артефакты:** `backend/Controllers/`, `backend/Services/`, `backend/Dtos/`, `/docs/api-collection/`.

## 5. База данных

PostgreSQL, база `course_applications`. Справочник должностей в 3НФ: название в `posts`, в заявке только `post_id`. Статусы вынесены в `application_statuses` (`code`, `name`), заявка хранит `status_id`. Схема и учебный seed: `/db/schema.sql`, `/db/seed.sql`, `/db/queries.sql`.

Доступ к данным — EF Core, контекст `backend/Data/AppDbContext.cs`. Миграции `InitialCreate` и `MoveStatusToLookup` лежат в `backend/Migrations/` и применяются командой `dotnet ef database update`. Строка подключения и ключ JWT — в user-secrets (`ConnectionStrings:Default`, `Jwt:Key`), в Git их нет.

Контрольная запись на скринах предзащиты: id 13, номер 11, тема «Требуется DevOps-инженер», `post_id` 4, исполнитель Иванова Анна (`assignee_user_id` 1), на карточке статус `New`. Проверка в SQL: `SELECT a.id, a.number, a.title, s.code AS status, a.assignee_user_id FROM applications AS a JOIN application_statuses AS s ON s.id = a.status_id WHERE a.id = 13`.

**Артефакты:** `/db`, `backend/Migrations/`, скрины в `/docs/reports/lab13/lab-13.md`.

## 6. Безопасность и тестирование

Аутентификация — JWT после `POST /api/auth/login`. Авторизация — роль из токена в `ApplicationService`. Без заголовка `Authorization` создание заявки отвечает 401. Руководитель подразделения не меняет статус (403). HR-специалист меняет статус только если он `assignee_user_id`.

Пароль учебных учёток `Passw0rd!` в таблице не хранится: `PasswordHasher<User>` пишет hash Identity. Матрица: `/docs/role-matrix.md`.

Пользовательский текст (тема, описание) на карточке выводится интерполяцией Vue, `v-html` в проекте нет — строка `<script>alert(1)</script>` остаётся текстом.

Позитив на заявке id 13: создание даёт 201 и статус `New`, назначение пишет `assigneeUserId` 1 (Иванова Анна), `PATCH …/status` отвечает 200. Негатив: POST без входа — 401; `sidorov` на POST — 403; смена статуса руководителем подразделения — 403; `InProgress` без исполнителя — 409.

**Артефакты:** `/docs/role-matrix.md`, `/docs/reports/lab-11.md`, `/docs/reports/lab13/lab-13.md`, корневой `.gitignore` (исключены `.env`, `bin`, `obj`, `node_modules`).

## 7. Поставка и вывод

Локальный контур описан в корневом `README.md`: создание базы, секреты, `dotnet ef database update`, `dotnet run`, `npm install` и `npm run dev`, порты 5173 и 5000, учебные логины. Облачный деплой не входит в семестр.

Выполнены создание заявки, список и карточка, назначение исполнителя, смена статуса, вход и разграничение ролей, хранение в PostgreSQL и сквозной прогон ЛР12–13. Известные ограничения: в таблице списка нет названия должности (оно есть на карточке); файл mock не подключён. Запас ВКР — мобильный клиент, 1С, поиск кандидатов и KPI (`/docs/known-defects.md`, граница в ТЗ).

Демо предзащиты: чеклист `/docs/predefense-check.md`, отчёт `/docs/reports/lab13/lab-13.md`. Ссылка на commit / tag демо появится после публикации репозитория; на момент записки изменения ЛР11–13 в рабочей копии, коммит не создавался.

**Артефакты:** `README.md`, `/docs/acceptance-check.md`, `/docs/predefense-check.md`, `/docs/reports/lab-12.md`, `/docs/reports/lab13/lab-13.md`.

---

## Приложение А. Таблица трассировки (кратко)

| Критерий ЛР1 | Где в UI | Запрос API | Где в БД |
|--------------|----------|------------|----------|
| 1. Создать | `/login` → `/new` (`CreateForm.vue`), затем `/list` и `/list/:id` | `POST /api/applications` → 201 | `applications`: `status = New`, `number`, `post_id`, `created_by_user_id` |
| 2. Назначить | Карточка заявки, селект исполнителя (`ApplicationCard.vue`), учётка `petrova` | `PATCH /api/applications/{id}/assignee` | `applications.assignee_user_id` |
| 3. В работу | Та же карточка, селект статуса, учётка назначенного `sidorov` | `PATCH /api/applications/{id}/status` | `applications.status_id` указывает на код `InProgress` |

## Приложение Б. Словарь своей темы

| Смысл на курсе | У вас |
|----------------|-------|
| Главный объект и путь API | заявка на приём, `/api/applications` |
| Справочник и поле-ссылка | должность, `post_id` |
| Кто создаёт | руководитель подразделения |
| Кого назначают | руководителя HR-отдела, HR-специалиста, технического специалиста |
| Кто смотрит сводку | руководитель подразделения, руководитель HR-отдела |
| Статус «новая» | `New` |
| Статус «в работе» | `InProgress` |
| Статус «закрыта» | `Closed` |
| Статус «отменена» | `Cancelled` |
| Заголовок | `title` |
| Описание | `description` |
