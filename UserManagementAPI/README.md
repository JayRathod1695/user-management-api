# User Management API

A simple but professional ASP.NET Core Web API built with .NET 8 to demonstrate:

- CRUD operations
- model validation with Data Annotations
- custom middleware for request logging
- clean separation of concerns with Controller, Service, and Repository layers

This project was developed with support from **GitHub Copilot** for:

- boilerplate code generation
- debugging and bug-fix suggestions
- middleware implementation improvements

## Tech Stack

- C#
- ASP.NET Core Web API
- .NET 8
- REST architecture

## Project Structure

```text
UserManagementAPI/
  Controllers/
    UsersController.cs
  Models/
    User.cs
  Services/
    UserService.cs
  Middleware/
    RequestLoggingMiddleware.cs
  Data/
    UserRepository.cs
  Program.cs
  appsettings.json
  README.md
```

## How to Run

From the `UserManagementAPI` directory:

```bash
dotnet restore
dotnet build
dotnet run
```

Swagger UI is available in development mode (typically at `https://localhost:xxxx/swagger`).

## API Endpoints

### 1) Get all users

- Method: `GET`
- Route: `/api/users`
- Success response: `200 OK`

### 2) Get user by ID

- Method: `GET`
- Route: `/api/users/{id}`
- Success response: `200 OK`
- Not found response: `404 NotFound`

### 3) Create user

- Method: `POST`
- Route: `/api/users`
- Success response: `201 Created`
- Validation failure response: `400 BadRequest`

### 4) Update user

- Method: `PUT`
- Route: `/api/users/{id}`
- Success response: `200 OK`
- Validation failure response: `400 BadRequest`
- Not found response: `404 NotFound`

### 5) Delete user

- Method: `DELETE`
- Route: `/api/users/{id}`
- Success response: `200 OK`
- Not found response: `404 NotFound`

## Example Request and Response

### Create user request

```http
POST /api/users
Content-Type: application/json

{
  "name": "Jane Doe",
  "email": "jane.doe@example.com",
  "age": 29
}
```

### Create user response

```json
{
  "id": 3,
  "name": "Jane Doe",
  "email": "jane.doe@example.com",
  "age": 29
}
```

## Validation Rules

The `User` model enforces:

- `Name`: required, 2 to 100 characters
- `Email`: required, valid email format
- `Age`: range 1 to 120

When validation fails, the API returns `400 BadRequest` with validation errors.

## Middleware Logging Example

Each request is logged in this format:

```text
[2026-03-16 12:30:21] GET /api/users
```
