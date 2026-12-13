# Cinema Web API

REST API на ASP.NET Core (.NET 10) з багатошаровою архітектурою (Clean Architecture), PostgreSQL + EF Core, CQRS (MediatR), FluentValidation, LanguageExt та інтеграційними тестами на xUnit + Testcontainers.

## Тема та мапінг ролей

Обрана предметна область: **Кінотеатр (`Cinema`)**.

| Роль із вимог | Сутність у проєкті | Опис |
|---|---|---|
| **Main** | `Movie` (`MovieId`) | Фільм (`Id`, унікальний `Title`, `Description`, `DurationMinutes`, `ReleaseDate`, `AgeRating`, `Attributes`, `CreatedAt`, `UpdatedAt`) |
| **Group** | `Genre` (`GenreId`) | Жанр (`Id`, унікальний `Name`, `CreatedAt`) |
| **Link** | `MovieGenre` | Проміжна таблиця many-to-many з композитним ключем `(MovieId, GenreId)` (`Cascade` до `Movie`, `Restrict` до `Genre`) |
| **Attachment** | `MovieImage` (`MovieImageId`) | Зображення/постер фільму (`Id`, `OriginalName`, `MovieId`, `Cascade` до `Movie`) |
| **Attributes** | `MovieAttributes` | Owned value object (`Director`, `Country`, `Language`, `BudgetMillions`), зберігається в колонці `attributes` типу `jsonb` |

## Архітектура та технології

- **Runtime:** .NET 10, ASP.NET Core Controllers
- **CQRS / Валідація / Функціональні типи:** MediatR, FluentValidation (`ValidationBehaviour` + `ValidationExceptionFilter`), LanguageExt (`Option<T>`, `Either<L, R>`)
- **БД:** PostgreSQL, EF Core (`Npgsql`), `snake_case`, code-first міграції з автозастосуванням під час старту
- **Документація API:** Swagger UI (`Swashbuckle.AspNetCore`) у середовищі Development
- **Тести:** xUnit, `WebApplicationFactory<Program>`, `Testcontainers.PostgreSql`, FluentAssertions

```text
├── Cinema.sln
├── README.md
├── src/
│   ├── Domain/          # сутності, типізовані Id, value objects
│   ├── Application/     # команди, обробники, валідатори, інтерфейси, помилки
│   ├── Infrastructure/  # ApplicationDbContext, конфігурації, міграції, репозиторії, сервіси
│   └── Api/             # контролери, DTO, фільтри, мапінг помилок, Program.cs
└── tests/
    ├── Tests.Common/          # IntegrationTestWebFactory, BaseIntegrationTest, test doubles
    ├── Tests.Data/            # фабрики тестових даних (MoviesTestData, GenresTestData)
    └── Api.Tests.Integration/ # інтеграційні тести контролерів та фільтрації
```

## Ендпоїнти

| Метод | Маршрут | Опис | Коди відповідей |
|---|---|---|---|
| `POST` | `/genres` | Створити жанр | `201`, `400`, `409` |
| `GET` | `/genres/{id}` | Отримати жанр за Id | `200`, `400`, `404` |
| `GET` | `/movies` | Список фільмів із призначеними жанрами | `200` |
| `GET` | `/movies/{id}` | Отримати фільм за Id | `200`, `400`, `404` |
| `POST` | `/movies/filter` | Фільтрація фільмів за полями сутності та `CreatedAt` | `200` |
| `POST` | `/movies` | Створити фільм із жанрами, атрибутами та сповіщенням | `201`, `400`, `404`, `409` |
| `PUT` | `/movies` | Оновити фільм і синхронізувати жанри в одній транзакції | `200`, `400`, `404`, `409` |
| `DELETE` | `/movies/{id}` | Видалити фільм (каскадно зі зв'язками та зображеннями) | `204`, `400`, `404` |
| `POST` | `/movies/{id}/images` | Завантажити зображення (`multipart/form-data`) | `201`, `400`, `404` |

## Локальний запуск API

Необхідно: **.NET 10 SDK** та **Docker** (або локальний PostgreSQL).

1. Запустіть контейнер PostgreSQL:
   ```bash
   docker run --name cinema-postgres -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=cinema-db -p 5432:5432 -d postgres
   ```
   *(Рядок підключення `DefaultConnection` задано в `src/Api/appsettings.Development.json`.)*

2. Запустіть застосунок із кореня репозиторію:
   ```bash
   dotnet run --project src/Api
   ```
   Під час старту `InitialiseDatabaseAsync()` автоматично застосує всі міграції EF Core.

3. Відкрийте Swagger UI:
   ```text
   http://localhost:5128/swagger
   ```

## Запуск інтеграційних тестів

Тестам потрібен лише **.NET 10 SDK** та запущений **Docker** — локальна база даних не використовується (Testcontainers автоматично піднімає та видаляє контейнер PostgreSQL).

```bash
dotnet test Cinema.sln
```
