# Sales Management API (.NET 10) — DDD & Clean Architecture

A cloud-ready Web API designed for sales management using Domain-Driven Design (DDD) and Clean Architecture principles. This project focuses on high-performance business rule execution, complete decoupling from external infrastructure, and strict software design consistency.

## 🚀 Architectural Decisions & Trade-offs (Seniorship Background)

When designing this system, specific architectural choices were made to highlight enterprise-ready software engineering standards:

*   **Decoupled Event-Driven Core:** Instead of tight coupling with a specific message broker (like RabbitMQ or Kafka), the domain triggers events locally using a lightweight `IEventPublisher` abstraction. This strategy isolates core business logic and ensures the application is ready to transition to a cloud infrastructure broker with zero friction or impact on the core code.
*   **CQRS Pattern with MediatR:** Commands and queries are strictly separated via MediatR pipeline behaviors. This decouples HTTP Controllers from application use cases, optimizes testing strategies, and enforces the single-responsibility principle across the application layer.
*   **Rich Domain Model (Anti-Anemic Domain):** All business rules, invariants, and validation logics (such as product thresholds and dynamic discounts) are embedded directly within the `Sale` and `SaleItem` entities. This prevents the anemic domain antipattern and protects the state of the entity across its entire lifecycle.
*   **Database Agnostic Architecture:** Persistence is abstracted away through a simulated repository pattern. This follows the fundamental Clean Architecture guideline stating that databases are mere implementation details, ensuring the domain layer remains pure and untouched by infrastructure infrastructure changes.

---

## 🛠️ Tech Stack & Tooling

*   **Backend Framework:** .NET 10 & C#
*   **Application Layer Messaging:** MediatR
*   **Data Validation:** FluentValidation (Input sanitization layer)
*   **Object Mapping:** AutoMapper
*   **Testing Suite:** xUnit, NSubstitute (Mocking), and Bogus (Data generation)
*   **API Documentation:** OpenAPI / Swagger

---

## 📐 Project Structure

The solution enforces a standard Clean Architecture boundary layout:
*   `Sales.Api` ──> Entry points, controllers, and pipeline middleware.
*   `Sales.Application` ──> Use cases, orchestration handlers (Commands/Queries), and input validation.
*   `Sales.Domain` ──> Enterprise core rules, rich entities, value objects, domain exceptions, and repository interfaces.
*   `Sales.Infrastructure` ──> External implementations, structured log publishers, and mock database persistence.
*   `Sales.Tests` ──> High-coverage domain logic and application request handlers tests.

---

## ⚙️ Core Business Rules

### Automated Discount Matrix
*   **1 – 3 Items:** No discount applied.
*   **4 – 9 Items:** 10% discount applied.
*   **10 – 20 Items:** 20% discount applied.
*   **Above 20 Items:** Exception thrown. Operational constraint breach.

### Transaction Invariants
*   Modifying or appending items to an already **Cancelled Sale** is forbidden.
*   Cancelling a parent `Sale` automatically forces the cascading cancellation of all nested `SaleItem` instances.
*   Active orders allow dynamic item merges, pricing updates, and quantities recalibrating seamlessly.

---

## 🧪 Testing Strategy & Execution

The system features robust coverage focusing heavily on core business calculations and handler behaviors:

*   **Domain Layer Tests:** Validates correct discount matrix calculation, state consistency mutations, and exception handling for illegal state transitions.
*   **Application Layer Tests:** Verifies standard request handler pipeline processing, event broadcast workflows, and mocked infrastructure interactions.

To execute the test suites locally, run:
```bash
dotnet test
```

To output results into a tracking schema log:
```bash
dotnet test --logger "trx;LogFileName=results.trx"
```

---

## 🏃 Getting Started

Restore dependencies:
```bash
dotnet restore
```

Build the application:
```bash
dotnet build
```

Run the Web API project:
```bash
dotnet run --project Sales.Api
```

Access the OpenAPI visual interface at:
`https://localhost:{port}/swagger`
