# To-Do List Backend API

A structured Backend API built with ASP.NET Core 8.0 following Clean Architecture principles and the Repository Pattern. This project isolates concerns across multiple layers to ensure maintainability, scalability, and clean data flow.

---

## Architectural Design and Practical Features

Beyond standard CRUD operations, the project includes several practical improvements to better reflect real-world API design:

**Strict Layer Separation (Clean Architecture)**
- Domain: Holds core database entities and system contracts, maintaining zero external dependencies.
- Services & ServicesAbstraction: Contains the core business logic, completely decoupled from controllers and infrastructure specifics.
- Persistence: Manages EF Core configurations, migrations, and database context tracking.
- Presentation (Class Library): Controllers are isolated into a separate class library to prevent bloating the startup hosting layer and achieve a higher degree of Separation of Concerns (SoC).

**Repository Pattern Implementation**
Decouples the business logic layer from the data access framework (EF Core), ensuring data storage operations are abstracted and easily testable.

**Data Transfer Objects (DTOs)**
Core database entities are protected from direct exposure. Incoming payloads and outgoing responses flow exclusively through dedicated structures (CreateTaskDto, UpdateTaskDto, TaskDto).

**Advanced Querying (Pagination and Filtering)**
Optimized the GET /api/tasks endpoint to support optional query parameters (isCompleted, page, pageSize). This prevents memory and performance bottlenecks as the dataset scales.

**RESTful Architecture and HTTP Status Codes**
Adhering to standard REST guidelines, returning explicit status codes such as 201 Created with a location header upon creation, and 204 NoContent upon successful deletion.

**Partial State Updates (PATCH Method)**
Integrated a targeted HttpPatch endpoint (api/tasks/{id}/toggle-status) to efficiently switch task completion states without transmitting or updating the entire resource payload.

---

## Prerequisites and Tech Stack

- Framework: .NET 8.0 SDK
- Database Engine: Microsoft SQL Server
- ORM: Entity Framework Core 8.0

---

## Installation and Setup Instructions

### 1. Database Connection Configuration
Open `appsettings.json` in the startup project and update the connection string to match your local SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=TodoDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Applying Database Migrations
Open the Package Manager Console in Visual Studio, then run:
Update-Database -Project ToDoList.Presistance -StartupProject "To-Do List"

### 3. Running the Application
- Set `To-Do List` as the Startup Project.
- Run the application (F5 or the Run button).
- Swagger UI will launch automatically at `https://localhost:XXXX/swagger/index.html`.

### 4. Testing and Verification
All endpoints are fully documented and testable through the Swagger UI interface.