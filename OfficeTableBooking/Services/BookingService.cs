using OfficeTableBooking.DTOs;
using OfficeTableBooking.Models;
using OfficeTableBooking.Repositories;

namespace OfficeTableBooking.Services;

/// <summary>
/// Service implementation for booking business logic
/// </summary>
public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ITableRepository _tableRepository;
    private readonly ILogger<BookingService> _logger;

    public BookingService(
        IBookingRepository bookingRepository,
        ITableRepository tableRepository,
        ILogger<BookingService> logger)
    {
        _bookingRepository = bookingRepository;
        _tableRepository = tableRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<BookingDto>> GetUserBookingsAsync(string userId)
    {
        _logger.LogDebug("Getting bookings for user: {UserId}", userId);
        var bookings = await _bookingRepository.GetByUserIdAsync(userId);
        return bookings.Select(MapToDto);
    }

    public async Task<BookingDto?> GetBookingByIdAsync(int id)
    {
        _logger.LogDebug("Getting booking by ID: {BookingId}", id);
        var booking = await _bookingRepository.GetByIdAsync(id);
        return booking != null ? MapToDto(booking) : null;
    }

    public async Task<BookingDto> CreateBookingAsync(CreateBookingDto createBookingDto)
    {
        _logger.LogDebug("Creating booking for user: {UserId}, table: {TableId}", createBookingDto.UserId, createBookingDto.TableId);

        // Validate business rules
        await ValidateBookingRequest(createBookingDto);

        // Create the booking entity
        var booking = new Booking
        {
            TableId = createBookingDto.TableId,
            UserId = createBookingDto.UserId,
            UserName = createBookingDto.UserName,
            UserEmail = createBookingDto.UserEmail,
            StartTime = createBookingDto.StartTime,
            EndTime = createBookingDto.EndTime,
            Notes = createBookingDto.Notes,
            Status = BookingStatus.Active
        };

        var createdBooking = await _bookingRepository.CreateAsync(booking);
        _logger.LogInformation("Created booking {BookingId} for user {UserId}", createdBooking.Id, createBookingDto.UserId);
        
        return MapToDto(createdBooking);
    }

    public async Task<BookingDto> CancelBookingAsync(int id, string userId)
    {
        _logger.LogDebug("Cancelling booking {BookingId} for user {UserId}", id, userId);

        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
        {
            throw new InvalidOperationException($"Booking with ID {id} not found");
        }

        if (booking.UserId != userId)
        {
            throw new UnauthorizedAccessException("You can only cancel your own bookings");
        }

        if (booking.Status != BookingStatus.Active)
        {
            throw new InvalidOperationException("Only active bookings can be cancelled");
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;

        var updatedBooking = await _bookingRepository.UpdateAsync(booking);
        _logger.LogInformation("Cancelled booking {BookingId} for user {UserId}", id, userId);
        
        return MapToDto(updatedBooking);
    }

    public async Task<IEnumerable<AvailableTableDto>> GetAvailableTablesAsync(int locationId, DateTime date)
    {
        _logger.LogDebug("Getting available tables for location {LocationId} on {Date}", locationId, date.Date);

        var tables = await _tableRepository.GetAvailableTablesAsync(locationId, date);
        var startOfDay = date.Date;
        var endOfDay = date.Date.AddDays(1);

        return tables.Select(table =>
        {
            var unavailableSlots = table.Bookings
                .Where(b => b.Status == BookingStatus.Active)
                .Select(b => new BookingSlotDto
                {
                    StartTime = b.StartTime,
                    EndTime = b.EndTime
                })
                .OrderBy(slot => slot.StartTime)
                .ToList();

            return new AvailableTableDto
            {
                Id = table.Id,
                Name = table.Name,
                Capacity = table.Capacity,
                Description = table.Description,
                IsAvailable = !unavailableSlots.Any(),
                UnavailableSlots = unavailableSlots
            };
        });
    }

    private async Task ValidateBookingRequest(CreateBookingDto createBookingDto)
    {
        // Check if user already has an active booking
        var hasActiveBooking = await _bookingRepository.HasActiveBookingAsync(createBookingDto.UserId);
        if (hasActiveBooking)
        {
            throw new InvalidOperationException("User already has an active booking. Only one active booking per user is allowed.");
        }

        // Check if table exists and is active
        var table = await _tableRepository.GetByIdAsync(createBookingDto.TableId);
        if (table == null)
        {
            throw new InvalidOperationException($"Table with ID {createBookingDto.TableId} not found or is not active");
        }

        // Validate booking time
        if (createBookingDto.StartTime >= createBookingDto.EndTime)
        {
            throw new ArgumentException("Start time must be before end time");
        }

        if (createBookingDto.StartTime < DateTime.UtcNow)
        {
            throw new ArgumentException("Cannot book a table in the past");
        }

        // Check if table is available for the requested time
        var isAvailable = await _bookingRepository.IsTableAvailableAsync(
            createBookingDto.TableId,
            createBookingDto.StartTime,
            createBookingDto.EndTime);

        if (!isAvailable)
        {
            throw new InvalidOperationException("Table is not available for the requested time period");
        }
    }

    private static BookingDto MapToDto(Booking booking)
    {
        return new BookingDto
        {
            Id = booking.Id,
            TableId = booking.TableId,
            TableName = booking.Table.Name,
            LocationName = booking.Table.Location.Name,
            UserId = booking.UserId,
            UserName = booking.UserName,
            UserEmail = booking.UserEmail,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            Notes = booking.Notes,
            Status = booking.Status,
            CreatedAt = booking.CreatedAt,
            CancelledAt = booking.CancelledAt
        };
    }
}