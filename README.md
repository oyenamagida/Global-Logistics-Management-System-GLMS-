# Global Logistics Management System (GLMS)

An enterprise-oriented logistics management platform developed for TechMove Logistics to modernise contract management, service request processing and financial operations.

## Overview

The Global Logistics Management System (GLMS) is designed to replace fragmented spreadsheets, emails and manual administrative processes with a centralised digital platform. It provides structured management of clients, logistics contracts and service requests, while enforcing business rules and supporting international currency conversion.

The project follows an incremental architectural approach, evolving from a monolithic ASP.NET Core MVC application into a Service-Oriented Architecture (SOA) with a dedicated RESTful Web API.

## Key Features

- **Contract Management:** Create, manage and track contracts through Draft, Active, Expired and On Hold statuses.
- **Client Management:** Maintain client information, contact details and regional data.
- **Service Request Processing:** Create service requests linked to contracts, with validation to prevent requests against invalid or expired contracts.
- **Document Management:** Upload and download signed PDF agreements associated with individual contracts.
- **Currency Conversion:** Integrate with an external exchange-rate API to convert USD amounts into ZAR.
- **Search and Filtering:** Filter contracts by status and date range using LINQ.
- **RESTful Web API:** Expose application functionality through dedicated API endpoints.
- **Authentication:** Incorporate authentication into the application.
- **Automated Testing:** Implement unit and API integration tests to validate business logic and application functionality.
- **Docker Containerisation:** Containerise the database, backend API and frontend application using Docker Compose.

## Technology Stack

| Category | Technologies |
|---|---|
| Backend | C#, ASP.NET Core MVC, ASP.NET Core Web API |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| API | REST, HTTP, JSON, Swagger / OpenAPI |
| Frontend | ASP.NET Core MVC, Razor |
| Testing | xUnit / NUnit, API Integration Testing |
| Architecture | Service-Oriented Architecture, Repository Pattern, Dependency Injection |
| DevOps | Docker, Docker Compose, GitHub |

## Architecture

The application evolves through three development stages:

1. **Enterprise Analysis & Architecture:** Define the system architecture, scalability requirements, design patterns and UML models.
2. **Core Application Development:** Build the initial MVC application, implement database relationships, business logic, external API integration and unit testing.
3. **Modernisation & Deployment:** Separate backend functionality into a dedicated Web API, decouple the MVC frontend from direct database access, introduce integration testing and containerise the application.

The intended containerised environment consists of:

- SQL Server – Database layer
- ASP.NET Core Web API – Backend services and business logic
- ASP.NET Core MVC – Presentation layer

## Getting Started

### Prerequisites

- .NET SDK
- Visual Studio 2022 or compatible IDE
- Microsoft SQL Server
- Docker Desktop (for containerised deployment)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY.git
   ```

2. Open the solution in Visual Studio.

3. Configure the database connection string and any required API settings.

4. Apply Entity Framework Core migrations:

   ```bash
   dotnet ef database update
   ```

5. Build and run the application.

### Docker Deployment

If the Docker configuration is available:

```bash
docker compose up --build
```

This starts the configured application services and their dependencies.

## Testing

The project incorporates automated testing to improve reliability and validate core functionality.

Testing areas include:

- Currency conversion calculations.
- File upload validation and restricted file types.
- Contract and service request business rules.
- API endpoint responses and HTTP status codes.
- Integration testing of API operations.

## Project Context

**Academic Project:** The Independent Institute of Education (IIE)  
**Modules:** Programming 3A (PROG7311) and Enterprise Application Development (EAPD7111/w)  
**Project Type:** Individual Project  
**Year:** 2026

## Author

Developed as part of my third-year software development studies, with a focus on enterprise application architecture, backend development, API design, automated testing and containerisation.
