# Office Table Booking API Test Script
# This script demonstrates the key functionality of the API

$baseUrl = "http://localhost:5218"
$headers = @{ "Content-Type" = "application/json" }

Write-Host "🏢 Office Table Booking API Test Suite" -ForegroundColor Green
Write-Host "==========================================" -ForegroundColor Green

# Test 1: Health Check
Write-Host "`n1️⃣ Testing Health Check..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$baseUrl/health" -Method Get
    Write-Host "✅ Health Check: $($response.status)" -ForegroundColor Green
    Write-Host "   Timestamp: $($response.timestamp)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ Health Check Failed: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Test 2: Get All Locations
Write-Host "`n2️⃣ Getting all locations..." -ForegroundColor Yellow
try {
    $locations = Invoke-RestMethod -Uri "$baseUrl/api/locations" -Method Get
    Write-Host "✅ Found $($locations.Count) locations:" -ForegroundColor Green
    foreach ($location in $locations) {
        Write-Host "   📍 $($location.name) - $($location.tableCount) tables" -ForegroundColor Cyan
    }
} catch {
    Write-Host "❌ Failed to get locations: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Test 3: Get Location Details
Write-Host "`n3️⃣ Getting location details..." -ForegroundColor Yellow
try {
    $locationDetail = Invoke-RestMethod -Uri "$baseUrl/api/locations/1" -Method Get
    Write-Host "✅ Location: $($locationDetail.name)" -ForegroundColor Green
    Write-Host "   Address: $($locationDetail.address)" -ForegroundColor Cyan
    Write-Host "   Tables: $($locationDetail.tables.Count)" -ForegroundColor Cyan
    foreach ($table in $locationDetail.tables) {
        Write-Host "   🪑 $($table.name) (Capacity: $($table.capacity))" -ForegroundColor Gray
    }
} catch {
    Write-Host "❌ Failed to get location details: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 4: Check Availability
Write-Host "`n4️⃣ Checking table availability..." -ForegroundColor Yellow
$availabilityRequest = @{
    locationId = 1
    date = (Get-Date).AddDays(1).ToString("yyyy-MM-dd")
} | ConvertTo-Json

try {
    $availability = Invoke-RestMethod -Uri "$baseUrl/api/bookings/availability" -Method Post -Body $availabilityRequest -Headers $headers
    Write-Host "✅ Available tables for tomorrow:" -ForegroundColor Green
    foreach ($table in $availability) {
        $status = if ($table.isAvailable) { "✅ Available" } else { "❌ Unavailable" }
        Write-Host "   🪑 $($table.name): $status" -ForegroundColor Cyan
        if ($table.unavailableSlots.Count -gt 0) {
            Write-Host "     Unavailable slots: $($table.unavailableSlots.Count)" -ForegroundColor Gray
        }
    }
} catch {
    Write-Host "❌ Failed to check availability: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 5: Create a Booking
Write-Host "`n5️⃣ Creating a test booking..." -ForegroundColor Yellow
$tomorrowStart = (Get-Date).AddDays(1).AddHours(9).ToString("yyyy-MM-ddTHH:mm:ssZ")
$tomorrowEnd = (Get-Date).AddDays(1).AddHours(11).ToString("yyyy-MM-ddTHH:mm:ssZ")

$bookingRequest = @{
    tableId = 1
    userId = "test-user-$(Get-Random)"
    userName = "Test User"
    userEmail = "test.user@company.com"
    startTime = $tomorrowStart
    endTime = $tomorrowEnd
    notes = "PowerShell API Test Booking"
} | ConvertTo-Json

try {
    $newBooking = Invoke-RestMethod -Uri "$baseUrl/api/bookings" -Method Post -Body $bookingRequest -Headers $headers
    Write-Host "✅ Booking created successfully!" -ForegroundColor Green
    Write-Host "   ID: $($newBooking.id)" -ForegroundColor Cyan
    Write-Host "   Table: $($newBooking.tableName)" -ForegroundColor Cyan
    Write-Host "   Time: $($newBooking.startTime) - $($newBooking.endTime)" -ForegroundColor Cyan
    $bookingId = $newBooking.id
    $userId = $newBooking.userId
} catch {
    Write-Host "❌ Failed to create booking: $($_.Exception.Message)" -ForegroundColor Red
    $bookingId = $null
}

# Test 6: Get User Bookings
if ($userId) {
    Write-Host "`n6️⃣ Getting user bookings..." -ForegroundColor Yellow
    try {
        $userBookings = Invoke-RestMethod -Uri "$baseUrl/api/bookings/user/$userId" -Method Get
        Write-Host "✅ Found $($userBookings.Count) bookings for user $userId" -ForegroundColor Green
        foreach ($booking in $userBookings) {
            Write-Host "   📅 $($booking.tableName) - $($booking.status)" -ForegroundColor Cyan
        }
    } catch {
        Write-Host "❌ Failed to get user bookings: $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Test 7: Try to Create Duplicate Booking (Should Fail)
if ($userId) {
    Write-Host "`n7️⃣ Testing business rule: One booking per user..." -ForegroundColor Yellow
    $duplicateBookingRequest = @{
        tableId = 2
        userId = $userId
        userName = "Test User"
        userEmail = "test.user@company.com"
        startTime = (Get-Date).AddDays(1).AddHours(14).ToString("yyyy-MM-ddTHH:mm:ssZ")
        endTime = (Get-Date).AddDays(1).AddHours(16).ToString("yyyy-MM-ddTHH:mm:ssZ")
        notes = "This should fail - duplicate booking"
    } | ConvertTo-Json

    try {
        $duplicateBooking = Invoke-RestMethod -Uri "$baseUrl/api/bookings" -Method Post -Body $duplicateBookingRequest -Headers $headers
        Write-Host "❌ Business rule failed - duplicate booking was allowed!" -ForegroundColor Red
    } catch {
        if ($_.Exception.Message -like "*409*" -or $_.Exception.Message -like "*already has an active booking*") {
            Write-Host "✅ Business rule enforced - duplicate booking rejected" -ForegroundColor Green
        } else {
            Write-Host "❌ Unexpected error: $($_.Exception.Message)" -ForegroundColor Red
        }
    }
}

# Test 8: Cancel the Booking
if ($bookingId -and $userId) {
    Write-Host "`n8️⃣ Canceling the test booking..." -ForegroundColor Yellow
    try {
        $cancelledBooking = Invoke-RestMethod -Uri "$baseUrl/api/bookings/$bookingId/cancel?userId=$userId" -Method Put -Headers $headers
        Write-Host "✅ Booking cancelled successfully!" -ForegroundColor Green
        Write-Host "   Status: $($cancelledBooking.status)" -ForegroundColor Cyan
        Write-Host "   Cancelled At: $($cancelledBooking.cancelledAt)" -ForegroundColor Cyan
    } catch {
        Write-Host "❌ Failed to cancel booking: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host "`n🎉 API test suite completed!" -ForegroundColor Green
Write-Host "📚 Visit http://localhost:5218 to explore the Swagger documentation" -ForegroundColor Cyan