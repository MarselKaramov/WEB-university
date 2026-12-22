# Отчёт · Лабораторная работа 10

Сервер пишет заявки в PostgreSQL через EF Core. Контроллер `ApplicationsController` оставлен прежним: те же пять маршрутов и те же коды ответов. Список в памяти убран из сервиса.

Проверка шла на локальном PostgreSQL `127.0.0.1:5433` без пароля: установленная служба на порту 5432 запрашивает пароль, и он в user-secrets не записывался. Сейчас секрет указывает на порт 5433. Для своей службы секрет нужно заменить на порт 5432 со своим паролем и снова выполнить `dotnet ef database update`. Эта миграция сначала удаляет прежние таблицы заявок и справочников.

Строка подключения лежит в user-secrets по ключу `ConnectionStrings:Default`. В репозитории пароля нет. `git grep -i password` находит только заглушку `dev-hash`, поле `password_hash`, пример `Password=ВАШ_ПАРОЛЬ` в README и `type="password"` у поля входа.

## Соответствие имён

| C# | PostgreSQL |
| --- | --- |
| `Id` | `id` |
| `PostId` | `post_id` |
| `CreatedAt` | `created_at` |
| `AssigneeUserId` | `assignee_user_id` |
| `DepartmentId` | `department_id` |
| `CreatedByUserId` | `created_by_user_id` |
| `StatusId` | `status_id` |

## Рестарт

До остановки API и после нового `dotnet run` одна и та же заявка:

| id | number | title | status | assigneeUserId |
| --- | --- | --- | --- | --- |
| 1 | 1 | Нужен аналитик в проект | InProgress | 5 |

Пока процесс был остановлен, та же строка читалась из таблицы:

```text
 id | number |          title          |   status   | assignee_user_id
----+--------+-------------------------+------------+------------------
  1 |      1 | Нужен аналитик в проект | InProgress |                5
```

## LINQ и SQL

Список заявок в сервисе:

```csharp
_db.Applications.OrderByDescending(item => item.CreatedAt)
```

Тот же смысл, что сортировка из `db/queries.sql`:

```sql
SELECT number, title, status, created_at
FROM applications
ORDER BY created_at DESC;
```

В запросе ЛР9 дополнительно есть фильтр `status = 'New'`. Метод списка его не ставит и возвращает все заявки.

## Чеклист методички

| Пункт | Результат |
| --- | --- |
| Пакеты EF Core и Npgsql, `dotnet ef` 10.0.16 | да |
| Пароль не в Git, строка подключения в user-secrets | да |
| `AppDbContext` и сущности по пяти таблицам | да |
| Папка `Migrations`, миграция `InitialCreate` | да |
| `dotnet ef database update`, таблицы видны в PostgreSQL | да |
| POST 201, запись в базе | да |
| GET списка 200, пустой список — `[]` | да |
| GET по id: 200 или 404 | да |
| PATCH assignee записан в базе | да |
| PATCH status: 200 после назначения, 409 без исполнителя | да |
| DELETE не добавлен | да |
| После рестарта тот же id | да |
| Контроллер проекта не заменялся | да |
