# Design Note – Book Catalog Platform

## Week 1 – Initial API Implementation

### What I Built

I built a REST API for managing a book catalog using ASP.NET Core. The API supports the basic CRUD operations:

- Create a book
- Get all books
- Get a book by ID
- Update a book
- Delete a book

I also implemented input validation, Swagger documentation, logging, and appropriate HTTP status codes.

### How the Solution Was Structured

For Week 1, I kept the project structure simple:

```text
BookCatalog.api
├── Controllers
│   └── BooksController.cs
├── Models
│   └── Book.cs
└── Program.cs
```

`BooksController` handles API requests and CRUD operations, while `Book` represents the book data.

I used an in-memory collection for storage because it was sufficient for the initial implementation.

### Key Decisions

I chose a simple project structure so I could focus on understanding ASP.NET Core fundamentals and building the required API functionality.

I used in-memory storage to keep the initial implementation straightforward. I also enabled Swagger for API testing and used ASP.NET Core's built-in logging to record important operations and errors.

### What I Would Improve

As the project grows, I wanted to introduce separate application layers, DTOs, a data-access abstraction, a real database, and more unit tests. These improvements became part of the subsequent development stages.

### Challenges

The main challenges during Week 1 were understanding ASP.NET Core logging and how Swagger works. Working through these areas helped me understand the basic structure and behaviour of an ASP.NET Core REST API.

---

## Week 2 – Architecture and Design Improvements

### How I Split the Layers and Why

In Week 2, I restructured the Book Catalog API into separate projects:

- `BookCatalog.api`
- `BookCatalog.BusinessLogic`
- `BookCatalog.Common`
- `BookCatalog.DataLayer`
- `BookCatalog.Tests`

`BookCatalog.api` contains the controllers and handles HTTP requests and responses. Controllers communicate with the business logic through `IBookService`.

`BookCatalog.BusinessLogic` contains the service layer and business operations.

`BookCatalog.Common` contains shared interfaces, models, and DTOs, including `IBookService`, `IBookRepository`, request DTOs, response DTOs, `BookFilter`, and `PagedResult`.

`BookCatalog.DataLayer` provides a separate place for data-access implementation.

I separated the solution into these projects to give each layer clearer responsibilities and make future changes easier.

An important design decision was making `BookService` depend on the `IBookRepository` abstraction instead of directly depending on a concrete repository implementation.

### Data Access Abstraction

I introduced `IBookRepository` to separate business logic from data storage.

The interface defines operations for:

- Retrieving books
- Creating books
- Updating books
- Deleting books
- Filtering and pagination

Initially, the repository used an in-memory collection to store books.

The abstraction made it possible to replace the in-memory implementation with a database-backed implementation without changing the controller or introducing database-specific logic into the service layer.

### DTOs and API Contracts

I separated API contracts from the internal `Book` model.

The API uses:

- `CreateBookRequest` for creating books
- `UpdateBookRequest` for updating books
- `BookResponse` for returning book information
- `BookFilter` for filtering and pagination
- `PagedResult<BookResponse>` for paginated responses

This separation prevents the internal entity from being exposed directly through the API and makes the application easier to maintain.

### How I Decided What to Test

I focused unit tests on important application behaviour, including:

- Main business operations
- Handling books that do not exist
- Input validation
- Filtering and pagination
- Invalid pagination values, such as `PageNumber = 0` and `PageSize = 0`

I used xUnit for unit testing and Moq for mocking dependencies.

Mocking the repository allowed me to test the business logic without depending on an external database or network.

I focused on meaningful test scenarios rather than aiming for 100% code coverage. The test suite contained 24 passing tests after these improvements.

### What Was Challenging to Change from Week 1

The most challenging part was restructuring code that was already working.

Introducing interfaces, DTOs, repository abstraction, pagination, filtering, and unit tests required coordinated changes across multiple projects.

For example, when an operation could return `null`, the return type needed to be updated consistently in the repository interface, implementation, service interface, and service implementation.

This helped me understand why separation of responsibilities, interfaces, and maintainable architecture are important as an application grows.

### Pagination and Filtering

The list endpoint supports filtering by:

- Title
- Author
- Published year

Filtering is applied before pagination, ensuring that `TotalCount` and `TotalPages` represent the filtered results.

Clients can specify `PageNumber` and `PageSize`.

The paginated response includes the current items, page number, page size, total count, and total pages.

I also implemented validation to reject invalid pagination values.

---

## Database Integration – Entity Framework Core and SQL Server

### Why I Introduced a Database

The initial implementation used in-memory storage, which was useful for understanding the basic API and repository design.

However, in-memory storage does not provide persistent data storage. To make the application more practical, I replaced the in-memory repository implementation with database-backed operations.

### Entity Framework Core Integration

I integrated Entity Framework Core with SQL Server.

The main changes included:

- Added Entity Framework Core SQL Server dependencies.
- Created `BookCatalogDbContext`.
- Added a `DbSet<Book>` for book entities.
- Created an initial database migration.
- Implemented database-based CRUD operations in `BookRepository`.
- Updated dependency injection to use the database-backed repository.

The repository continues to implement `IBookRepository`, so the service layer can work with the repository abstraction without depending directly on Entity Framework Core.

### Database Migration

I created an initial migration to generate the `Books` table.

The table contains the following fields:

- `Id`
- `Title`
- `Author`
- `PublishedYear`

This provides a persistent storage structure for book records.

### Docker Support

I also added a multi-stage Dockerfile using .NET 10 SDK and ASP.NET runtime images.

The Dockerfile restores, builds, and publishes the API application, making it easier to package the application into a container.

---

## Current Project Status

The Book Catalog API now includes:

- ASP.NET Core REST API
- Layered architecture with separate projects
- Dependency injection
- Repository and service abstractions
- DTOs and input validation
- CRUD operations
- Filtering and pagination
- Entity Framework Core
- SQL Server integration
- Database migrations
- xUnit and Moq unit tests
- Swagger documentation
- Logging
- Dockerfile

The project has evolved from a simple API using in-memory storage into a layered application with database integration and automated tests.

## Future Improvements

Possible future improvements include:

- Adding authentication and authorization.
- Improving error handling and API response consistency.
- Expanding unit and integration test coverage.
- Improving Docker configuration and deployment.
- Adding more advanced search and filtering capabilities.

My main focus throughout the project has been improving code organization, maintainability, testability, and the separation of responsibilities while gradually introducing more practical backend development concepts.
The main improvement in Week 2 was making the existing application easier to understand, test, and change rather than simply adding more features.

