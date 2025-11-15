# UserManagementAPI

An ASP.NET Core Web API for managing users, built for TechHive Solutions.  
This project demonstrates CRUD operations, validation, middleware (logging, error handling, authentication), and testing with Postman/HTTP files.

---

token - use `my-secret-token`

---

## 🚀 Features
- **CRUD Endpoints**: Create, Read, Update, Delete users.
- **Validation**: Ensures only valid user data (name, email, department).
- **Middleware**:
  - Logging (method, path, status code).
  - Error handling (consistent JSON error responses).
  - Authentication (token-based access).
- **Pagination & Filtering**: Query users by department with paging support.
- **Swagger UI**: Interactive API documentation.

---

## 🛠️ Tech Stack
- [.NET 8 LTS](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) (or newer)
- ASP.NET Core Web API
- Swagger / Swashbuckle
- Postman / REST Client for testing

---

## 📂 Project Structure
UserManagementAPI/ 
├── Controllers/ 
    │ 
    └── UsersController.cs 
├── Models/ 
    │ 
    └── User.cs 
├── Program.cs 
├── Middleware/ 
    │ 
    ├── LoggingMiddleware.cs 
    │ 
    ├── ErrorHandlingMiddleware.cs 
    │ 
    └── AuthenticationMiddleware.cs 
├── UserManagementAPI.http # Test file 
└── README.md


---

## ▶️ Getting Started

### Prerequisites
- Install [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).
- Install Visual Studio 2022 / VS Code.

### Run the API
```bash
dotnet restore
dotnet run
