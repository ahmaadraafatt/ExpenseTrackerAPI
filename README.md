# ExpenseTrackerAPI

A RESTful Web API built with ASP.NET Core 9 and Entity Framework Core to manage personal expenses.

## Features

- Create, retrieve, update, and delete expenses.
- Filter expenses by category.
- Filter expenses by date range.
- Pagination with page number, page size, total count, and total pages.
- Expense summary grouped by category.
- Calculate total expenses within a specified date range.
- Input validation using Data Annotations.
- Asynchronous database operations.
- Entity Framework Core migrations.
- SQL Server database integration.

## Technologies Used

- C#
- ASP.NET Core 9 Web API
- Entity Framework Core 9
- SQL Server
- LINQ
- Swagger / OpenAPI
- Git & GitHub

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
├
