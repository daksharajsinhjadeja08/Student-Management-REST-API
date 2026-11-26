# Student Management REST API

A Student Management REST API developed using **ASP.NET Core Web API and C#**. This project demonstrates REST API development, CRUD operations, custom middleware, and a structured project architecture.

## Project Overview

The Student Management REST API allows users to manage student records through HTTP requests. It provides operations to add, view, update, and delete student information.

## Technologies Used

- ASP.NET Core Web API
- C#
- .NET 10
- REST API
- Middleware
- Visual Studio 2022
- OpenAPI

## Features

- Add a new student
- Retrieve all students
- Retrieve a student by ID
- Update student details
- Delete a student
- Custom Exception Middleware
- Dependency Injection
- Organized project structure

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Students` | Get all students |
| GET | `/api/Students/{id}` | Get student by ID |
| POST | `/api/Students` | Add a new student |
| PUT | `/api/Students/{id}` | Update student details |
| DELETE | `/api/Students/{id}` | Delete a student |

## Project Structure

```text
StudentManagementAPI
│
├── Controllers
│   └── StudentsController.cs
│
├── Middleware
│   └── ExceptionMiddleware.cs
│
├── Models
│   └── Student.cs
│
├── Services
│   └── StudentService.cs
│
├── Properties
├── Program.cs
├── appsettings.json
└── StudentManagementAPI.http
```

## Student Model

The Student model contains the following properties:

- Id
- Name
- Age
- Email
- Course

## How to Run the Project

1. Clone or download this repository.
2. Open `StudentManagementAPI.sln` in Visual Studio 2022.
3. Build the solution.
4. Run the project using `Ctrl + F5`.
5. Open the OpenAPI documentation:

```text
https://localhost:7179/openapi/v1.json
```

6. Use the `StudentManagementAPI.http` file in Visual Studio to test API requests.

*Note: The HTTPS port may differ depending on your local configuration.*

## Data Storage

This project currently uses an in-memory list to store student records. Data is temporary and will be lost when the application restarts.

## Learning Outcomes

- Understanding REST API architecture
- Implementing CRUD operations
- Working with ASP.NET Core Controllers
- Understanding custom middleware
- Using Dependency Injection
- Organizing an ASP.NET Core Web API project

## Author

Developed as a practical project to learn ASP.NET Core Web API development.
