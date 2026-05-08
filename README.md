# 🚀 Secure Student Management API

A **secure and scalable RESTful API** built with **ASP.NET Core Web API**, implementing authentication, authorization, and clean architecture principles.

This project demonstrates real-world backend development concepts including **JWT authentication, refresh tokens, role-based access control, repository pattern, and DTO-based design**.

---

## 📌 Features

### 🔐 Authentication & Authorization
- User registration (Student / Admin)
- JWT Authentication (Access Token)
- Refresh Token mechanism
- Token revocation on logout
- Role-based authorization (Admin / Student)

---

### 👨‍🎓 Student Management
- Create, Read, Update, Delete (CRUD) students
- Link students with departments
- DTO-based responses for clean API structure
- Custom validation (Age vs Date of Birth)

---

### 🏢 Department Management
- Full CRUD operations
- Retrieve students per department
- Aggregated data (student count per department)
- Business logic messages based on data

---

### 🧠 Architecture & Best Practices
- Repository Pattern (Generic + Specific repositories)
- DTO layer for request/response separation
- Entity Framework Core configurations
- Clean separation of concerns
- Role seeding on startup

---

### 🛡️ Security & Middleware
- JWT Bearer authentication
- Issuer & Audience validation
- Custom logging middleware
- Global exception handling support
- CORS policy configuration

---

### 📊 Documentation
- Swagger UI (OpenAPI) integration for testing and documentation

---

## 🛠️ Tech Stack

- ASP.NET Core Web API  
- Entity Framework Core  
- ASP.NET Identity  
- JWT Authentication  
- SQL Server  
- Swagger (OpenAPI)  
- Serilog (Logging)

---

## 📂 Project Structure
APID01
│
├── Controllers
│ ├── AuthController
│ ├── StudentController
│ └── DepartmentController
│
├── DTOs
├── Models
├── Repositories
├── Services
├── Configurations
├── Middlewares
└── CustomValidation

---

## 🎯 Purpose of the Project

This project was built to practice and demonstrate:
- Secure API design
- Authentication & Authorization flow
- Clean architecture principles
- Real-world backend development patterns


