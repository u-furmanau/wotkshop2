# Office Table Booking API Documentation

## Main Idea

The Office Table Booking API is a RESTful web service designed to manage the reservation of tables in various office locations. The system allows users to:
- View available office locations and their tables
- Check table availability for a specific date
- Book a table for a specific time range
- View and manage their own bookings (including cancellation)

**Key Principles:**
- Each office location can have multiple tables
- Each table belongs to one location and can be booked for a specific date/time range
- A user can have only one active booking at a time
- No authentication or admin features are required (for simplicity)
- Logging and environment-specific configuration are included for maintainability and diagnostics

## How to Use

### 1. Run the API
- Make sure you have .NET 8.0 SDK installed
- Navigate to the `OfficeTableBooking` directory
- Restore dependencies and run the API:
  ```powershell
  dotnet restore
  dotnet run
  ```
- The API will be available at `http://localhost:5218` (see console output for the exact port)

### 2. Explore the API
- Open your browser and go to `http://localhost:5218` to access the Swagger UI for interactive documentation and testing.
- You can also use the provided `OfficeTableBooking.http` file or tools like Postman/curl to make requests.

### 3. Main Endpoints

#### Locations
- `GET /api/locations` — List all office locations
- `GET /api/locations/{id}` — Get details of a specific location (including tables)
- `GET /api/locations/{id}/tables` — List all tables for a location

#### Bookings
- `POST /api/bookings/availability` — Check available tables for a location and date
- `POST /api/bookings` — Create a new booking (user can only have one active booking)
- `GET /api/bookings/user/{userId}` — View all bookings for a user
- `PUT /api/bookings/{id}/cancel?userId={userId}` — Cancel a booking (only by the user who created it)

#### Health
- `GET /health` — Check API health status

### 4. Example Usage

**Check Table Availability:**
```http
POST /api/bookings/availability
Content-Type: application/json

{
  "locationId": 1,
  "date": "2025-10-07"
}
```

**Create a Booking:**
```http
POST /api/bookings
Content-Type: application/json

{
  "tableId": 1,
  "userId": "user123",
  "userName": "John Doe",
  "userEmail": "john.doe@company.com",
  "startTime": "2025-10-07T09:00:00Z",
  "endTime": "2025-10-07T11:00:00Z",
  "notes": "Team meeting"
}
```

**Cancel a Booking:**
```http
PUT /api/bookings/1/cancel?userId=user123
```

### 5. Logging & Environments
- Logging is enabled using Serilog (console and file output)
- Environment-specific settings are in `appsettings.json` and `appsettings.Development.json`
- In development, CORS and Swagger UI are enabled by default

### 6. Sample Data
- The API starts with sample locations and tables for easy testing
- No external database is required (uses in-memory database by default)

---

For more details, see the `README.md` or open the Swagger UI for live API documentation and testing.