# ExpenseTrackerAPI

A RESTful Web API built with **ASP.NET Core 9** and **Entity Framework Core** for managing personal expenses. It supports full CRUD operations, filtering by category and date range, pagination, and a spending summary grouped by category.

![Swagger UI](docs/swagger.png)

## Features

- Create, retrieve, update, and delete expenses.
- Filter expenses by category.
- Filter expenses by date range (the end date includes the whole day).
- Pagination with page number, page size, total count, and total pages.
- Spending summary grouped by category, with the overall total.
- Input validation using Data Annotations.
- Asynchronous database operations.
- Database migrations with Entity Framework Core.

## Technologies Used

- C#
- ASP.NET Core 9 Web API
- Entity Framework Core 9
- SQL Server (LocalDB)
- LINQ
- Swagger / OpenAPI (Swashbuckle)
- Git & GitHub

## Expense Properties

| Property | Type | Description |
|---|---|---|
| Id | int | Unique expense identifier |
| Title | string | Expense title (required, max 100 characters) |
| Amount | decimal | Expense amount (must be greater than 0) |
| Description | string? | Optional description |
| Category | ExpenseCategory | Expense category (see below) |
| Date | DateTime | Date of the expense |

### Expense Categories

| Value | Category |
|---|---|
| 0 | Food |
| 1 | Clothes |
| 2 | Transportation |
| 3 | Entertainment |
| 4 | Shopping |
| 5 | Other |

## API Endpoints

Base URL: `/api/Expenses`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Expenses` | Get expenses (with filtering and pagination) |
| GET | `/api/Expenses/{id}` | Get an expense by ID |
| POST | `/api/Expenses` | Create a new expense |
| PUT | `/api/Expenses/{id}` | Update an existing expense |
| DELETE | `/api/Expenses/{id}` | Delete an expense |
| GET | `/api/Expenses/summary` | Get total spending grouped by category |

### Get Expenses: Query Parameters

All parameters are optional.

| Parameter | Type | Default | Description |
|---|---|---|---|
| expenseCategory | int (enum) | - | Return only expenses in this category |
| startDate | DateTime | - | Return expenses on or after this date |
| endDate | DateTime | - | Return expenses up to and including this date |
| pageNumber | int | 1 | Page number (must be 1 or more) |
| pageSize | int | 5 | Items per page (1 to 100) |

Example: `GET /api/Expenses?expenseCategory=0&startDate=2026-12-01&endDate=2026-12-31&pageNumber=1&pageSize=10`

### Get Summary: Query Parameters

| Parameter | Type | Description |
|---|---|---|
| startDate | DateTime | Optional. Start of the range |
| endDate | DateTime | Optional. End of the range (inclusive) |

## Example Requests and Responses

### Create an Expense

**POST** `/api/Expenses`

```json
{
  "title": "Lunch",
  "amount": 85.50,
  "description": "Chicken shawarma",
  "category": 0,
  "date": "2026-12-01T00:00:00"
}
```

A successful request returns `201 Created` with the new expense and a `Location` header pointing to it.

### Get Expenses (paginated)

**GET** `/api/Expenses?pageNumber=1&pageSize=5`

```json
{
  "pageNumber": 1,
  "pageSize": 5,
  "totalCount": 12,
  "totalPages": 3,
  "expenses": [
    {
      "id": 1,
      "title": "Lunch",
      "amount": 85.50,
      "description": "Chicken shawarma",
      "category": 0,
      "date": "2026-12-01T00:00:00"
    }
  ]
}
```

### Get Summary

**GET** `/api/Expenses/summary?startDate=2026-12-01&endDate=2026-12-31`

```json
{
  "expenses": [
    { "category": 0, "totalAmount": 420.50 },
    { "category": 2, "totalAmount": 150.00 }
  ],
  "totalExpenses": 570.50
}
```

If there are no expenses in the selected range, `totalExpenses` is `0`.

## HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 OK | Request completed successfully |
| 201 Created | Expense created successfully |
| 204 No Content | Update or delete completed successfully |
| 400 Bad Request | Invalid request data or invalid pagination parameters |
| 404 Not Found | The requested expense does not exist |

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server LocalDB
- Visual Studio or Visual Studio Code

### Installation

1. Clone the repository:

```bash
git clone https://github.com/ahmaadraafatt/ExpenseTrackerAPI.git
```

2. Go to the project folder:

```bash
cd ExpenseTrackerAPI
```

3. Update the connection string in `appsettings.json` if needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ExpenseTrackerDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;"
  }
}
```

4. Create the database by applying the migrations.

Using the Package Manager Console:

```powershell
Update-Database
```

Or using the .NET CLI:

```bash
dotnet ef database update
```

5. Run the application:

```bash
dotnet run
```

6. Open Swagger UI at the URL shown in the terminal, for example:

`http://localhost:5190/swagger`

## Project Structure

```text
ExpenseTrackerAPI/
├── Controllers/
│   └── ExpensesController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── DTOs/
│   └── ExpenseDTO.cs
├── Entities/
│   ├── Expense.cs
│   └── ExpenseCategory.cs
├── Migrations/
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
└── ExpenseTrackerAPI.csproj
```

## What I Practiced

- Building RESTful APIs with ASP.NET Core.
- Implementing pagination with `Skip` and `Take`, using a stable `OrderBy`.
- Filtering data dynamically with LINQ.
- Grouping and aggregating data with `GroupBy` and `Sum`.
- Using DTOs for incoming data and validating them with Data Annotations.
- Returning proper HTTP status codes.
- Writing asynchronous database code with EF Core.
- Managing database changes with EF Core migrations.

## Current Limitations and Future Improvements

- There is no authentication yet, so all expenses are shared. A planned improvement is JWT authentication with per-user expenses.
- Categories are sent and returned as numbers. Returning their names (for example, `"Food"`) would make the API easier to use.
- Unit and integration tests are not added yet.

## License

This project was created for learning and portfolio purposes.
