# Assignment: Interface-Based Polymorphism

### Objective

Demonstrate polymorphism in TypeScript by implementing an interface with multiple backends and separating logic into appropriate layers.

---

## **Requirements**

- Define an interface with 4 method signatures (e.g., create, read, update, delete).
- Create two service classes that implement this interface:
- One using SQL Server as the database provider (can be mocked if needed).
- One using an in-memory data structure.
- Implement a repository layer responsible only for database operations.
- Implement a service layer that handles business logic and interacts with the repository.
- The code should reflect a clear separation of concerns between data access and business logic.

## **Language**: TypeScript
