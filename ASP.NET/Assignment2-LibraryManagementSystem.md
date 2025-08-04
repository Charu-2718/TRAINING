- Creating the web api solution with presentation layer, data access layer and business layer
  ![alt text](Images/image.png)
- Connecting the layers with their respective layers
  ![alt text](Images/image-1.png)
- Adding packages
  ![alt text](Images/image-2.png)
  ![alt text](Images/image-3.png)
- To connect with ssms
  ![alt text](Images/image-4.png)
  ![alt text](Images/image-5.png)

- The folder structure loks like this

![alt text](Images/image-6.png)

- The database in SSMS 

![alt text](Images/image-7.png)


# Book Management API (Assignment2)

## Project Overview
This is a layered ASP.NET Core Web API for managing **Books** and **Authors**. It demonstrates designing a clean architecture with separation of concerns (Presentation, Business/Service, Data), use of Entity Framework Core with migrations and seeding, DTOs to shape and protect the surface API, and standard RESTful CRUD endpoints. The project uses code-first EF Core with data seeding, dependency injection, validation attributes, and handles JSON reference cycles gracefully.

## Concepts Learned
- **ASP.NET Core Web API**: Building RESTful endpoints using controllers, model binding, response types (Ok, NotFound, CreatedAtAction, NoContent, BadRequest).
- **Dependency Injection (DI)**: Registering services (`IAuthorService`, `IBookService`) and `DbContext` in the DI container and consuming them in controllers.
- **Entity Framework Core (Code First)**: Configuring `DbContext`, relationships, cascading deletes, value defaults, data annotations for validation, and seeding using `HasData` with migrations.
- **DTOs (Data Transfer Objects)**: Designing input/output models to decouple domain entities from API contracts and avoid over-posting.
- **Auto-mapping patterns (manual here)**: Converting between entities and DTOs in controllers/services to shape API responses.
- **Service Layer (Business Logic)**: Encapsulating data access and mutation logic behind interfaces (`IAuthorService`, `IBookService`) for testability and separation.
- **Error handling and validation**: Throwing and catching exceptions for mismatch or invalid operations, responding with appropriate HTTP status codes.
- **Swagger/OpenAPI**: API exploration and documentation generation.


## High-Level Architecture
```
Presentation Layer (Controllers)  <-- depends on -- Service Layer (Interfaces + Implementations)  <-- depends on -- Data Layer (EF Core DbContext + Models)
``` 

## Features Implemented
- CRUD for Authors and Books
- Relation: Book belongs to Author (one-to-many)
- Cascading delete of books when author is removed
- Data seeding of sample authors and books
- Validation via data annotations
- Swagger documentation and JSON options configuration

## File Descriptions
### Program / `Program.cs` (top-level)
- Bootstraps the web application: configures services, DB context, Swagger, JSON options, and middleware pipeline.  
- Concepts: Dependency Injection, middleware, environment-based configuration, DbContext registration.

### Controllers/
#### `BooksController.cs`
- Exposes RESTful endpoints under `/api/books` for CRUD operations on `Book` entities.  
- Accepts `BookCreateDto` and `BookUpdateDto` to prevent direct entity binding.  
- Uses `IBookService` abstraction to perform operations.  
- Handles status codes: 200 (Ok), 201 (Created), 204 (NoContent), 400 (BadRequest), 404 (NotFound).  
- Concepts: Model binding, action results, exception handling, route parameters.

#### `AuthorsController.cs`
- Exposes RESTful endpoints under `/api/authors` for CRUD operations on `Author` entities.  
- Uses DTOs (`AuthorCreateDto`, `AuthorUpdateDto`) and service abstraction `IAuthorService`.  
- Similar status code handling and update semantics as `BooksController`.

### Data/
#### `ApplicationDbContext.cs`
- EF Core `DbContext` definition that exposes `Authors` and `Books` as `DbSet<>`.  
- Configures the relationship (one-to-many with cascade delete), default value for `Biography`, and seeds initial data via `HasData`.  
- Concepts: Fluent API configuration, entity relationships, seeding, cascades.

### Models/
#### `Book.cs`
- Domain entity representing a book.  
- Includes validation attributes (`[Required]`, `[MaxLength]`), column type customization for decimal price, and navigation to `Author`.  
- Concepts: Data annotations for validation, relational navigation properties.

#### `Author.cs`
- Domain entity representing an author.  
- Has validation attributes, required fields, email validation, and collection of related `Books`.  
- Concepts: Default values, navigational collections, data integrity via annotations.

### Services/
#### `AuthorService.cs`
- Concrete implementation of `IAuthorService`.  
- Handles fetching (with eager loading of related books), creating, updating (with ID mismatch guard), and deleting authors.  
- Concepts: Service abstraction, EF Core operations, exception handling, optimistic concurrency assumptions.

### Services/Interfaces
#### `IAuthorService.cs`
- Interface defining contract for author operations (GetById, GetAll, Create, Update, Delete).  
- Enables decoupling controller from data implementation for testability.

#### `IBookService.cs` (note: the implementation file wasn’t included in the snippet)
- Interface defining contract for book-related operations, using `BookReadDto` for reads and accepting entity for create/update.  
- Should mirror `AuthorService` patterns but adapted to DTOs and includes a read projection with nested author summary.

### DTOs (`Assinment2.DTOs` namespace`)

#### Book DTOs:
- `BookCreateDto` / `BookUpdateDto`: Input models for create/update; `BookUpdateDto` extends to include `Id` for matching.  
- `BookReadDto`: Output shape with nested `AuthorSummaryDto` to avoid deep cycles.  
- `BookSummaryDto`: Lightweight summary for embedding in other DTOs.

#### Author DTOs:
- `AuthorCreateDto` / `AuthorUpdateDto`: Input shapes with the same ID mismatch guard pattern.  
- `AuthorReadDto`: Output shape that includes a list of `BookSummaryDto` to show authored books without full book depth.  
- `AuthorSummaryDto`: Lightweight author info for embedding in book outputs.

