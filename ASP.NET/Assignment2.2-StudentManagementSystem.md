- Create the project with presentation layer, business layer and data access layer

![alt text](Images/image-8.png)

- Connecting the layers with respective layers

![alt text](Images/image-9.png)

- Installing packages

![alt text](Images/image-10.png)

![alt text](Images/image-11.png)

![alt text](Images/image-12.png)

- The folder structure is: 

![alt text](Images/image-13.png)

- The database in SSMS:

![alt text](Images/image-14.png)


# Student Management API 

## Overview
This project implements a **Student Management API** using a **3-tier architecture**:
- **DataAccessLayer** → Database models, `DbContext`.
- **BusinessLayer** → Business logic, validation rules, DTOs, and service implementations.
- **PresentationLayer** → ASP.NET Core Web API with controllers and logging.

Database: **SQL Server** (view/manage via SSMS).  

---

## Features Implemented

### Students
- Full CRUD operations
- Get by department/year
- Get GPA status (Pass if GPA > 2.0, else Fail)
- Email must be unique

### Courses
- Full CRUD operations
- Get by department
- Course code must be unique

### Common
- Validation with DataAnnotations
- Proper HTTP status codes (200, 201, 204, 400, 404, 409)
- SQL Server connection with EF Core
- Swagger UI for testing
- Logging via `ILogger<T>` in controllers

---

## Concepts Covered

1. **3-Tier Architecture**
   - Separation into Data, Business, and Presentation layers.
   - Project references to allow cross-layer interaction.

2. **Entity Framework Core**
   - `DbContext` configuration.
   - Defining models with `DataAnnotations`.
   - Applying migrations & updates.
   - Seeding initial data with `HasData()`.

3. **SQL Server Integration**
   - Connection via `appsettings.json`.
   - Managing DB with SSMS.

4. **DTOs & Business Logic**
   - Mapping between Entities and DTOs.
   - Enforcing business rules (unique email/code, GPA pass/fail).

5. **Swagger UI**
   - Auto-generated API documentation.
   - Configured to launch automatically.

6. **Logging**
   - Used `ILogger<T>` for tracing actions, warnings, and errors in controllers.
   - Console output filtering via `appsettings.json`.

7. **Error Handling**
   - Conflict (409) for duplicates.
   - Not Found (404) for missing records.
   - Bad Request (400) for invalid data.

---

## Errors Faced & Solutions

### 1. **Missing DataAnnotations**
**Error:**
```
The type or namespace name 'RequiredAttribute' could not be found
```
**Cause:** Missing `using System.ComponentModel.DataAnnotations;`  
**Solution:** Added the `using` statement in model files.

---

### 2. **Inconsistent Accessibility**
**Error:**
```
Inconsistent accessibility: return type 'Task<IEnumerable<StudentDto>>' is less accessible...
```
**Cause:** DTO classes were not `public`.  
**Solution:** Changed `class` declarations in DTOs to `public`.

---

### 3. **AppDbContext inaccessible**
**Error:**
```
'AppDbContext' is inaccessible due to its protection level
```
**Cause:** `AppDbContext` was not marked `public`.  
**Solution:** Changed `AppDbContext` to `public class AppDbContext`.

---


## API Endpoints

### Students
- `GET /api/students` – list all
- `GET /api/students/{id}` – get by ID
- `GET /api/students/department/{department}`
- `GET /api/students/year/{year}`
- `GET /api/students/{id}/gpa`
- `POST /api/students`
- `PUT /api/students/{id}`
- `DELETE /api/students/{id}`

### Courses
- `GET /api/courses` – list all
- `GET /api/courses/{id}`
- `GET /api/courses/department/{department}`
- `POST /api/courses`
- `PUT /api/courses/{id}`
- `DELETE /api/courses/{id}`

---

##  Viewing Logs
- Logs appear in console with level, source, and message.
- Adjust log level in `appsettings.json`:
  ```json
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
  ```

---
# How the layers/components interact

![alt text](Images/image-15.png)

I have used mermaid editor