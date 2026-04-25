# AuthFlowAPI 🔐

## Description
A secure ASP.NET Core Web API for managing users with JWT authentication and full CRUD operations.

## Features
- JWT Authentication with token-based login
- Protected CRUD endpoints (require valid Bearer token)
- Role-based claims structure (Admin role)
- Input validation for user data
- Global exception handling middleware
- Logging middleware for request/response tracking

## Tools Used
- ASP.NET Core Web API
- Microsoft.AspNetCore.Authentication.JwtBearer
- Microsoft.IdentityModel.Tokens

## API Endpoints

### Auth
| Method | Endpoint         | Auth Required | Description        |
|--------|-----------------|---------------|--------------------|
| POST   | /api/auth/login | ❌            | Returns JWT token  |

### Users
| Method | Endpoint         | Auth Required | Description        |
|--------|-----------------|---------------|--------------------|
| GET    | /api/users      | ✅            | Get all users      |
| GET    | /api/users/{id} | ✅            | Get user by ID     |
| POST   | /api/users      | ✅            | Create a user      |
| PUT    | /api/users/{id} | ✅            | Update a user      |
| DELETE | /api/users/{id} | ✅            | Delete a user      |

## How to Test (Postman)

### 1. Get Token
**POST** `/api/auth/login`

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

### 2. Use Token on CRUD Requests
Add header:
```
Authorization: Bearer YOUR_TOKEN_HERE
```

## Running the Project
1. Clone the repository
2. Open in Visual Studio
3. Restore NuGet packages (`Microsoft.AspNetCore.Authentication.JwtBearer`)
4. Run using IIS Express or `dotnet run`

## GitHub
[https://github.com/Lunar0769/AuthFlowAPI](https://github.com/Lunar0769/AuthFlowAPI)
