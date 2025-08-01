# Secure Leave Management System

A comprehensive leave management solution built with ASP.NET Core, implementing clean architecture principles and secure authentication.

## Features

- **JWT Authentication**: Secure API endpoints with JSON Web Token authentication
- **Role-Based Authorization**: Different access levels for administrators and regular users
- **Leave Management**: Complete workflow for requesting, approving, and tracking leave
- **User Management**: User registration, profile management, and role assignment
- **Clean Architecture**: Separation of concerns with distinct layers (API, Application, Core, Infrastructure)

## Technology Stack

- **ASP.NET Core 9**: Modern web framework for building APIs
- **Entity Framework Core**: ORM for database operations
- **JWT Authentication**: For secure API access
- **Swagger/OpenAPI**: API documentation and testing

## Project Structure

- **LeaveManagement.API**: API controllers and configuration
- **LeaveManagement.Application**: Application services, interfaces, and models
- **LeaveManagement.Core**: Domain entities and repository interfaces
- **LeaveManagement.Infrastructure**: Data access, repositories, and external services
- **LeaveManagement.UnitTests**: Unit tests for the application

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server (or other compatible database)

### Installation

1. Clone the repository
   ```
   git clone https://github.com/bishalthakur0/Secure-Leave-Management-System.git
   ```

2. Navigate to the project directory
   ```
   cd Secure-Leave-Management-System
   ```

3. Build the solution
   ```
   dotnet build
   ```

4. Run the application
   ```
   dotnet run --project src/LeaveManagement.API/LeaveManagement.API.csproj
   ```

5. Access the API documentation
   ```
   http://localhost:5268/swagger
   ```

## API Endpoints

- **Auth**: User authentication and token generation
- **Users**: User management operations
- **LeaveTypes**: Leave type configuration
- **LeaveRequests**: Leave request submission and approval workflow

## License

This project is licensed under the MIT License - see the LICENSE file for details.