#  Book Management API 

##  Overview
This project is a **simple ASP.NET Core Web API** for managing books using **in-memory data** (`BookData` class).  
It demonstrates **CRUD** operations, search functionality, **model validation**, and proper use of **HTTP status codes**.

---

##  Features
- **Get all books**
- **Get book by ID**
- **Create a new book** with validation
- **Update an existing book**
- **Delete a book**
- **Search books** by author
- Uses **dependency injection** to inject services
- Returns proper **HTTP responses** for success and errors

---

##  Project Structure
```
Practice1/
 ├── Controllers/
 │    └── BookController.cs       # API endpoints
 ├── Data/
 │    └── BookData.cs             # In-memory book list
 ├── Models/
 │    └── Book.cs                 # Book model with validation
 ├── Services/
 │    ├── BookService.cs          # Business logic implementation
 │    └── IBookService.cs         # Service interface
 ├── Program.cs                   # App startup
 └── README.md                    # Documentation
```

---

##  Concepts Used

### **1. `[ApiController]` Attribute**
- Automatically handles **model binding**, **validation errors**, and generates `400 Bad Request` if model state is invalid.
- Applied to `BookController` to enable API-specific features.

### **2. `[Route("api/[controller]")]`**
- Sets the base route for the controller.
- `[controller]` is replaced by the controller’s class name minus `Controller` (e.g., `BookController` → `book`).

### **3. `ControllerBase`**
- Base class for API controllers without views.
- Provides helper methods like `Ok()`, `NotFound()`, `BadRequest()`, etc.

### **4. HTTP Method Attributes**
- `[HttpGet]` → Fetch data.
- `[HttpPost]` → Create data.
- `[HttpPut]` → Update existing data.
- `[HttpDelete]` → Delete data.
- `[HttpGet("search")]` → Custom route for searching.

### **5. `IActionResult`**
- Return type for controller methods.
- Allows returning **different HTTP responses** (`Ok()`, `BadRequest()`, `NotFound()`, etc.) depending on logic.

### **6. HTTP Response Helpers**
- `Ok(object)` → **200 OK**
- `CreatedAtAction()` → **201 Created** with `Location` header
- `BadRequest(object)` → **400 Bad Request**
- `NotFound(object)` → **404 Not Found**
- `Conflict(object)` → **409 Conflict**

### **7. `[FromBody]` and `[FromQuery]`**
- `[FromBody]` → Reads data from request body (usually JSON).
- `[FromQuery]` → Reads data from query string parameters.

### **8. Model Validation**
- `[Required]` → Field must be provided.
- `[StringLength(n)]` → Restricts max length.
- `[DataType(DataType.MultilineText)]` → UI hint for text areas (in scaffolding tools).

### **9. `List<T>`**
- A generic collection to store books in memory.
- Supports methods like `Add()`, `Remove()`, `FirstOrDefault()`.


---

##  Learnings
1. **Model validation** ensures bad data is rejected early.
2. **Dependency injection** makes the code testable and maintainable.
3. **Proper HTTP status codes** make APIs self-explanatory.
4. **In-memory data** is useful for prototyping without a database.


---

##  Errors Faced & Solutions

| Error | Cause | Solution |
|-------|-------|----------|
| `Id must be a positive integer.` | Passing `id <= 0` in URL | Added a check in `GetById` method |
| **Duplicate book ID** | Adding book with an existing `Id` | Used `Any()` to check before adding |
| **404 Not Found** | No book found for given `Id` | Return `NotFound()` instead of crashing |
| **Model binding errors** | Missing `[ApiController]` or incorrect request body | Added `[ApiController]` and correct `[FromBody]` usage |
| **Case-sensitive search** | `Contains()` default comparison is case-sensitive | Used `StringComparison.OrdinalIgnoreCase` |

---

##  Example API Requests

### Get all books
```http
GET /api/book
```

### Get book by ID
```http
GET /api/book/2
```

### Search books
```http
GET /api/book/search?author=Jane
```

### Create book
```http
POST /api/book
Content-Type: application/json

{
  "id": 8,
  "title": "New Book",
  "author": "Test Author",
  "description": "Sample description."
}
```

### Update book
```http
PUT /api/book/2
Content-Type: application/json

{
  "title": "Updated Title"
}
```

### Delete book
```http
DELETE /api/book/5
```
