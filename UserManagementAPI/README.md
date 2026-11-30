# User Management API

A simple ASP.NET Core (.NET 8) minimal API for managing users, built with GitHub Copilot.

## Features
- **CRUD endpoints**: `GET /users`, `GET /users/{id}`, `POST /users`, `PUT /users/{id}`, `DELETE /users/{id}`
- **Validation**: name (2–100 chars), valid email, age 0–120, unique email (409 on duplicates)
- **Middleware**: error handling, bearer-token authentication, request logging
- **Pagination**: `GET /users?page=1&pageSize=20`

## Run
```bash
dotnet run
```
The URL is printed in the console (e.g. `http://localhost:5000`).

## Authentication
Send `Authorization: Bearer secret-token-123` with every request
(change the token via the `ApiToken` setting in `appsettings.json`).

## Test
Open `UserManagementAPI.http` in VS Code (REST Client extension) or Visual Studio and run the requests.

## Status codes
| Code | Meaning |
|------|---------|
| 200/201/204 | Success |
| 400 | Validation failed |
| 401 | Missing/invalid token |
| 404 | User not found |
| 409 | Email already exists |
| 500 | Unexpected server error |

See `DEBUGGING_WITH_COPILOT.md` for the debugging notes.
