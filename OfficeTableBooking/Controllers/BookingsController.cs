using Microsoft.AspNetCore.Mvc;
using OfficeTableBooking.DTOs;
using OfficeTableBooking.Services;

namespace OfficeTableBooking.Controllers;

/// <summary>
/// API controller for managing table bookings
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(IBookingService bookingService, ILogger<BookingsController> logger)
    {
        _bookingService = bookingService;
        _logger = logger;
    }

    /// <summary>
    /// Get available tables for a specific location and date
    /// </summary>
    /// <param name="request">Availability request with location ID and date</param>
    /// <returns>List of available tables with booking information</returns>
    [HttpPost("availability")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAvailability([FromBody] AvailabilityRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _logger.LogInformation("Checking availability for location {LocationId} on {Date}", request.LocationId, request.Date.Date);
            var availableTables = await _bookingService.GetAvailableTablesAsync(request.LocationId, request.Date);
            return Ok(availableTables);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking availability for location {LocationId} on {Date}", request.LocationId, request.Date);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while checking availability");
        }
    }

    /// <summary>
    /// Get all bookings for a specific user
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <returns>List of user's bookings</returns>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetUserBookings(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return BadRequest("User ID is required");
        }

        try
        {
            _logger.LogInformation("Getting bookings for user: {UserId}", userId);
            var bookings = await _bookingService.GetUserBookingsAsync(userId);
            return Ok(bookings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bookings for user: {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving user bookings");
        }
    }

    /// <summary>
    /// Get a specific booking by ID
    /// </summary>
    /// <param name="id">The booking ID</param>
    /// <returns>The booking details</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetBookingById(int id)
    {
        try
        {
            _logger.LogInformation("Getting booking with ID: {BookingId}", id);
            var booking = await _bookingService.GetBookingByIdAsync(id);
            
            if (booking == null)
            {
                _logger.LogWarning("Booking with ID: {BookingId} not found", id);
                return NotFound($"Booking with ID {id} not found");
            }

            return Ok(booking);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting booking with ID: {BookingId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the booking");
        }
    }

    /// <summary>
    /// Create a new table booking
    /// </summary>
    /// <param name="createBookingDto">The booking creation request</param>
    /// <returns>The created booking</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto createBookingDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _logger.LogInformation("Creating booking for user {UserId}, table {TableId}", createBookingDto.UserId, createBookingDto.TableId);
            var booking = await _bookingService.CreateBookingAsync(createBookingDto);
            return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, booking);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already has an active booking"))
        {
            _logger.LogWarning(ex, "User {UserId} already has an active booking", createBookingDto.UserId);
            return Conflict(ex.Message);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not available"))
        {
            _logger.LogWarning(ex, "Table {TableId} is not available for the requested time", createBookingDto.TableId);
            return Conflict(ex.Message);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid booking request for user {UserId}", createBookingDto.UserId);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking for user {UserId}, table {TableId}", createBookingDto.UserId, createBookingDto.TableId);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the booking");
        }
    }

    /// <summary>
    /// Cancel a booking
    /// </summary>
    /// <param name="id">The booking ID</param>
    /// <param name="userId">The user ID (for authorization)</param>
    /// <returns>The cancelled booking</returns>
    [HttpPut("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CancelBooking(int id, [FromQuery] string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return BadRequest("User ID is required");
        }

        try
        {
            _logger.LogInformation("Cancelling booking {BookingId} for user {UserId}", id, userId);
            var booking = await _bookingService.CancelBookingAsync(id, userId);
            return Ok(booking);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning("Booking {BookingId} not found", id);
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized cancellation attempt for booking {BookingId} by user {UserId}", id, userId);
            return Unauthorized(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid cancellation request for booking {BookingId}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling booking {BookingId} for user {UserId}", id, userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while cancelling the booking");
        }
    }
}