# Office Table Booking API

A comprehensive REST API for managing office table bookings across multiple locations built with ASP.NET Core 8.0.

## Features

### 🏢 Location Management
- **Get all locations** with table counts
- **Get location details** with available tables
- **View tables by location**

### 📅 Table Booking System
- **Check availability** for specific locations and dates
- **Create bookings** with business rule validation
- **View user bookings** with complete history
- **Cancel bookings** with proper authorization

### 🔒 Business Rules
- **One active booking per user** - Users can only have one active booking at a time
- **No double booking** - Tables cannot be booked for overlapping time periods
- **No past bookings** - Cannot book tables for past dates/times
- **User authorization** - Users can only cancel their own bookings

## Architecture

This API follows **Clean Architecture** principles with clear separation of concerns:

```
├── Models/           # Domain entities (Location, Table, Booking)
├── DTOs/            # Data transfer objects for API communication
├── Data/            # Entity Framework DbContext and configuration
├── Repositories/    # Data access layer with Repository pattern
├── Services/        # Business logic layer
├── Controllers/     # API endpoints and HTTP handling
└── Program.cs       # Application configuration and startup
```

### Design Patterns Used
- **Repository Pattern** for data access abstraction
- **Dependency Injection** for loose coupling
- **Service Layer Pattern** for business logic
- **DTO Pattern** for API data contracts

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: Entity Framework Core with In-Memory Database
- **Logging**: Serilog with console and file outputs
- **Documentation**: Swagger/OpenAPI
- **Architecture**: Clean Architecture with SOLID principles

## API Endpoints

### Locations
- `GET /api/locations` - Get all locations with table counts
- `GET /api/locations/{id}` - Get location details with tables
- `GET /api/locations/{id}/tables` - Get all tables for a location

### Bookings
- `POST /api/bookings/availability` - Check table availability for a date
- `GET /api/bookings/user/{userId}` - Get all bookings for a user
- `GET /api/bookings/{id}` - Get specific booking details
- `POST /api/bookings` - Create a new booking
- `PUT /api/bookings/{id}/cancel` - Cancel a booking

### Health Check
- `GET /health` - Application health status

## Sample Data

The API comes pre-loaded with sample data:

### Locations
1. **Downtown Office** - 123 Main St (3 tables)
2. **Tech Hub** - 456 Innovation Blvd (3 tables)
3. **Business Center** - 789 Commerce Ave (2 tables)

### Tables
- Conference rooms, meeting rooms, and collaboration spaces
- Capacities ranging from 4 to 15 people
- All tables include descriptions and amenities

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Any IDE supporting .NET (Visual Studio, VS Code, etc.)

### Running the Application

1. **Clone and navigate to the project:**
   ```bash
   cd OfficeTableBooking
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build
   ```

4. **Run the application:**
   ```bash
   dotnet run
   ```

5. **Access the API:**
   - **Swagger UI**: http://localhost:5218
   - **API Base**: http://localhost:5218/api
   - **Health Check**: http://localhost:5218/health

## Configuration

### Environment-Specific Settings

#### Development (appsettings.Development.json)
- **Detailed logging** with Debug level
- **CORS enabled** for all origins
- **Swagger UI** available at root path

#### Production (appsettings.json)
- **Information level** logging
- **File-based logging** with daily rotation
- **Structured logging** with Serilog

### Logging

The application uses **Serilog** for structured logging:
- **Console output** for development
- **File logging** with daily rotation (logs/ directory)
- **Request logging** for all HTTP requests
- **Contextual logging** throughout the application

## API Usage Examples

### Check Table Availability
```bash
POST /api/bookings/availability
Content-Type: application/json

{
  "locationId": 1,
  "date": "2024-10-07"
}
```

### Create a Booking
```bash
POST /api/bookings
Content-Type: application/json

{
  "tableId": 1,
  "userId": "user123",
  "userName": "John Doe",
  "userEmail": "john.doe@company.com",
  "startTime": "2024-10-07T09:00:00Z",
  "endTime": "2024-10-07T11:00:00Z",
  "notes": "Team standup meeting"
}
```

### Get User Bookings
```bash
GET /api/bookings/user/user123
```

### Cancel a Booking
```bash
PUT /api/bookings/1/cancel?userId=user123
```

## Error Handling

The API provides comprehensive error handling:
- **400 Bad Request** - Invalid request data or validation errors
- **401 Unauthorized** - User not authorized for the requested action
- **404 Not Found** - Requested resource doesn't exist
- **409 Conflict** - Business rule violations (e.g., double booking)
- **500 Internal Server Error** - Unexpected server errors

## Business Logic Validation

### Booking Creation Validation
1. **User can only have one active booking**
2. **Table must exist and be active**
3. **Start time must be before end time**
4. **Cannot book in the past**
5. **Table must be available for the requested time**

### Booking Cancellation Validation
1. **Booking must exist**
2. **User can only cancel their own bookings**
3. **Only active bookings can be cancelled**

## Data Models

### Location
- Id, Name, Description, Address
- Collection of Tables

### Table
- Id, Name, LocationId, Capacity, Description
- Belongs to one Location
- Has multiple Bookings

### Booking
- Id, TableId, UserId, UserName, UserEmail
- StartTime, EndTime, Notes
- Status (Active, Cancelled, Completed)
- Timestamps (CreatedAt, CancelledAt)

## Future Enhancements

### Potential Features
- **User Authentication** with JWT tokens
- **Admin panel** for location/table management
- **Email notifications** for booking confirmations
- **Recurring bookings** support
- **Real-time availability** with SignalR
- **Database migration** to SQL Server/PostgreSQL
- **Docker containerization**
- **API rate limiting**
- **Caching layer** with Redis

### Scalability Considerations
- **Database optimization** with proper indexing
- **Horizontal scaling** with load balancers
- **Microservices architecture** for large deployments
- **Event sourcing** for audit trails
- **CQRS pattern** for read/write separation

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes following the established patterns
4. Add appropriate tests
5. Update documentation
6. Submit a pull request

## License

This project is licensed under the MIT License - see the LICENSE file for details.