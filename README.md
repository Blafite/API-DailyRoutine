# DailyRoutine - Life OS API

A production-ready Life Management System (Life OS) backend built with **.NET 8 Web API** and **Clean Architecture**.

## Features

- **Tasks** — CRUD with priority scoring (impact + priority + deadline proximity)
- **Projects** — CRUD with auto-calculated progress from linked tasks
- **Goals (OKR)** — CRUD with progress based on linked tasks and projects
- **Finance Tracking** — CRUD with monthly summaries by category
- **Habits** — CRUD with completion logging and streaks
- **JWT Authentication** — Register/Login with user isolation

## Architecture

```
DailyRoutine.sln
├── src/
│   ├── DailyRoutine.Domain/           # Entities, Enums, Repository interfaces
│   ├── DailyRoutine.Application/      # DTOs, Service interfaces & implementations
│   ├── DailyRoutine.Infrastructure/   # EF Core, DbContext, Repositories, JWT
│   └── DailyRoutine.API/              # Controllers, Middleware, Program.cs
```

**Dependency flow:** API → Infrastructure → Application → Domain

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/download/) (14+)
- [EF Core CLI tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Blafite/API-DailyRoutine.git
cd API-DailyRoutine
```

### 2. Configure the database

Update the connection string in `src/DailyRoutine.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=dailyroutine;Username=postgres;Password=postgres"
  }
}
```

### 3. Run database migrations

```bash
dotnet ef database update --project src/DailyRoutine.Infrastructure --startup-project src/DailyRoutine.API
```

### 4. Run the API

```bash
dotnet run --project src/DailyRoutine.API
```

The API will start at `http://localhost:5000` (or `https://localhost:5001`).

### 5. Open Swagger UI

Navigate to `http://localhost:5000/swagger` to explore and test all endpoints.

## API Endpoints

### Authentication

| Method | Endpoint             | Description       |
|--------|----------------------|-------------------|
| POST   | `/api/auth/register` | Register new user |
| POST   | `/api/auth/login`    | Login             |

### Tasks

| Method | Endpoint           | Description      |
|--------|--------------------|------------------|
| GET    | `/api/tasks`       | Get all tasks    |
| GET    | `/api/tasks/{id}`  | Get task by ID   |
| POST   | `/api/tasks`       | Create task      |
| PUT    | `/api/tasks/{id}`  | Update task      |
| DELETE | `/api/tasks/{id}`  | Delete task      |

### Projects

| Method | Endpoint              | Description         |
|--------|-----------------------|---------------------|
| GET    | `/api/projects`       | Get all projects    |
| GET    | `/api/projects/{id}`  | Get project by ID   |
| POST   | `/api/projects`       | Create project      |
| PUT    | `/api/projects/{id}`  | Update project      |
| DELETE | `/api/projects/{id}`  | Delete project      |

### Goals

| Method | Endpoint           | Description      |
|--------|--------------------|------------------|
| GET    | `/api/goals`       | Get all goals    |
| GET    | `/api/goals/{id}`  | Get goal by ID   |
| POST   | `/api/goals`       | Create goal      |
| PUT    | `/api/goals/{id}`  | Update goal      |
| DELETE | `/api/goals/{id}`  | Delete goal      |

### Finance

| Method | Endpoint                              | Description           |
|--------|---------------------------------------|-----------------------|
| GET    | `/api/finance`                        | Get all entries       |
| GET    | `/api/finance/{id}`                   | Get entry by ID       |
| POST   | `/api/finance`                        | Create entry          |
| PUT    | `/api/finance/{id}`                   | Update entry          |
| DELETE | `/api/finance/{id}`                   | Delete entry          |
| GET    | `/api/finance/summary?year=&month=`   | Monthly summary       |

### Habits

| Method | Endpoint                  | Description          |
|--------|---------------------------|----------------------|
| GET    | `/api/habits`             | Get all habits       |
| GET    | `/api/habits/{id}`        | Get habit by ID      |
| POST   | `/api/habits`             | Create habit         |
| PUT    | `/api/habits/{id}`        | Update habit         |
| DELETE | `/api/habits/{id}`        | Delete habit         |
| POST   | `/api/habits/{id}/log`    | Log habit completion |
| GET    | `/api/habits/{id}/logs`   | Get habit logs       |

## Business Rules

### Task Priority Score

Calculated dynamically as: `(Impact × 3) + (Priority × 2) + DeadlineScore`

- **Impact**: Low=1, Medium=2, High=3
- **Priority**: Low=1, Medium=2, High=3, Critical=4
- **Deadline**: Overdue=5, Today=4, This week=3, This month=2, Later=1, None=0

### Project Progress

Auto-calculated: `(completed tasks / total tasks) × 100`

### Goal Progress

Average of:
- Linked tasks completion percentage
- Linked projects average progress

### Financial Summary

Monthly aggregation of income, expenses, balance, and per-category breakdown.

## Seed Data

On first run, the database is seeded with:
- 1 demo user (`demo@dailyroutine.com` / `Demo@123`)
- 1 goal, 1 project, 5 tasks, 4 finance entries, 3 habits with logs

## AWS Deployment

This API is designed to run on AWS. Recommended setup:

### Database: Amazon RDS for PostgreSQL

1. Create an RDS PostgreSQL instance (or Aurora PostgreSQL for high availability):
   ```
   Engine: PostgreSQL 14+
   Instance class: db.t3.micro (free tier) or db.t3.small+
   Storage: 20 GB gp3
   ```

2. Update the connection string with your RDS endpoint:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=your-instance.xxxxxxxxxxxx.us-east-1.rds.amazonaws.com;Port=5432;Database=dailyroutine;Username=postgres;Password=your-rds-password;SSL Mode=Require;Trust Server Certificate=true"
     }
   }
   ```

3. Run migrations against the RDS instance:
   ```bash
   dotnet ef database update --project src/DailyRoutine.Infrastructure --startup-project src/DailyRoutine.API
   ```

### Hosting Options

| Service | Best For | Notes |
|---------|----------|-------|
| **ECS Fargate** | Containerized deployment | Serverless containers, auto-scaling |
| **Elastic Beanstalk** | Simplest setup | Managed .NET platform, quick deploy |
| **App Runner** | Container from source | Auto-build and deploy from GitHub |
| **Lambda + API Gateway** | Cost optimization | Pay-per-request, requires adapter |

### Environment Variables (Production)

In production, use environment variables or AWS Secrets Manager instead of `appsettings.json`:

```bash
ConnectionStrings__DefaultConnection="Host=...;Port=5432;Database=dailyroutine;..."
Jwt__Key="your-production-secret-key-min-32-chars"
Jwt__Issuer="DailyRoutine"
Jwt__Audience="DailyRoutineApp"
```

### Security Checklist for Production

- [ ] Replace JWT key with a strong, unique secret (use AWS Secrets Manager)
- [ ] Restrict CORS to your frontend domain only
- [ ] Enable HTTPS only (disable HTTP)
- [ ] Set RDS to private subnet (no public access)
- [ ] Use IAM database authentication or Secrets Manager for DB credentials
- [ ] Enable RDS automated backups and encryption at rest

## Tech Stack

- .NET 8 Web API
- Entity Framework Core 8
- PostgreSQL (Npgsql) — AWS RDS / Aurora compatible
- BCrypt.Net (password hashing)
- JWT Bearer Authentication
- Swagger/OpenAPI (Swashbuckle)

## License

MIT
