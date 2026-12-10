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

## Backend (ЛР7)

```bash
cd backend
dotnet restore
dotnet run
```

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger (страница интерфейса: http://localhost:5000/swagger/index.html)
- Данные заявок пока в памяти, после перезапуска пропадут.
- `/health` проверяет только доступность процесса (`liveness`), а не создание заявки.
- Настоящее создание появится в ЛР8.
