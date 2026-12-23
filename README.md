# 📝 ITI Exam System — Backend API

A REST API for an online examination system built for the **Information Technology Institute (ITI)** structure of branches, tracks, courses, instructors, and students. Instructors generate exams for their courses, and students take randomized exams and get **automatic grading** with a per-question breakdown. Exam generation, answer saving, and correction run through **SQL Server stored procedures**, called from an **ASP.NET Core 9** Web API.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-9.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?logo=swagger&logoColor=black)

---

## ✨ Features

**Instructor**
- View the branches and tracks they teach in, and the courses of each track
- **Generate an exam** for a course by choosing the number of True/False and MCQ questions
- View the exams of a course

**Student**
- View enrolled courses
- Get a **random exam** for a course
- Submit answers, which are saved and **graded automatically**
- View exam history and a detailed result for each exam (each question, the chosen answer, the model answer, and the grade)

**Platform**
- JWT authentication with role-based authorization (`Instructor`, `Student`)
- **Result pattern** for consistent success and error responses (typed errors per feature)
- Soft delete on entities (`IsDeleted`)
- Swagger UI with XML documentation

## 🧰 Tech Stack

| Area | Technologies |
|---|---|
| Framework | ASP.NET Core 9 Web API, C# |
| Data | Entity Framework Core 9 (database-first), SQL Server, LINQ |
| Database logic | T-SQL stored procedures, table-valued parameters |
| Auth | JWT Bearer |
| Mapping | Mapster, AutoMapper |
| Docs | Swagger / Swashbuckle |

## 🏗️ Architecture

A layered architecture: **Controllers → Services → EF Core DbContext**. Business logic lives in services, and the heavy exam logic runs inside the database.

```text
ITIExamSystem/
├── Controllers/    # Auth, Branches, Tracks, Courses, Exams
├── Services/       # Business logic (interfaces + implementations)
├── Contracts/      # Request and response models (DTOs)
├── Data/
│   ├── ApplicationDbContext/   # DbContext
│   └── Models/                 # Entities (Branch, Track, Course, Question, Exam, StudentExam, ...)
├── Abstractions/   # Result, Error, and PaginatedList types
├── Errors/         # Typed errors per feature
├── Helpers/        # Token generation
└── Settings/       # Mapping profiles
```

### Database design

The model covers: `Branch`, `Track`, `BranchTrack`, `BranchTrackInstructor`, `Instructor`, `Student`, `StudentCourse`, `InstructorCourse`, `Course`, `Topic`, `Question`, `Choice`, `QuestionChoice`, `Exam`, `ExamQuestion`, `StudentExam`, `StudentAnswer`, and `User`.

Three stored procedures do the core exam work:

| Procedure | Purpose |
|---|---|
| `sp_examgen` | Generates an exam for a course with N True/False and M MCQ questions |
| `sp_SaveExamAns` | Saves a student's answers (passed as the `answersTB` table type) |
| `sp_correctExam` | Grades the submitted exam |

## 🔌 API Overview

All routes are under `/api`. 🔒 means a JWT is required.

| Area | Endpoint | Role |
|---|---|---|
| Auth | `POST /Auth/Login` | Public |
| Branches | 🔒 `GET /Instructors/{InstructorId}/Branches` | Instructor |
| Tracks | 🔒 `GET /Instructors/{InstructorId}/Branches/{BranchId}/Tracks` | Instructor |
| Courses | 🔒 `GET /Instructors/{InstructorId}/Branches/{BranchId}/Tracks/{TrackId}` | Instructor |
| Courses | 🔒 `GET /Instructors/{InstructorId}/Courses` | Any |
| Courses | 🔒 `GET /Students/{StudentId}/Courses` | Student |
| Courses | 🔒 `GET /Courses/{CourseId}/GetById` | Any |
| Exams | 🔒 `POST /Courses/Exams/Add` | Instructor |
| Exams | 🔒 `GET /Courses/{CourseId}/Exams` | Any |
| Exams | 🔒 `GET /Students/{StudentId}/Courses/{CourseId}/getRandomExam` | Student |
| Exams | 🔒 `POST /Students/{StudentId}/Exams/{ExamId}` (submit answers) | Any |
| Exams | 🔒 `GET /Students/{StudentId}/Exams` | Any |
| Exams | 🔒 `GET /Students/{StudentId}/Exams/{ExamId}/getExamDetails` | Any |
| Exams | 🔒 `GET /Exams/{ExamId}` and `GET /Exams/{ExamId}/GetById` | Any |

Example: generate an exam

```http
POST /api/Courses/Exams/Add
Authorization: Bearer <token>

{ "courseName": "C#", "numOfTF": 5, "numOfMCQ": 10 }
```

Example: submit answers

```http
POST /api/Students/1/Exams/12
Authorization: Bearer <token>

{ "questionAnswers": [ { "examQuestionId": 1, "choiceAnswerId": 3 } ] }
```

The full contract is available in **Swagger UI** at `/swagger`.

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server with the **ITI exam database** (tables and the three stored procedures above, plus the `answersTB` table type). The schema scripts are not part of this repository.

### 1. Clone

```bash
git clone https://github.com/KHALEDMO07/ITIExamSystem.git
cd ITIExamSystem/ITIExamSystem
```

### 2. Configure the connection string

Use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) so credentials stay out of source control:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=ITIExam;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 3. Run

```bash
dotnet run
```

Open Swagger UI at the URL shown in the console (add `/swagger`).
