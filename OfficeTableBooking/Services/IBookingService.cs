using OfficeTableBooking.DTOs;

namespace OfficeTableBooking.Services;

/// <summary>
/// Service interface for booking business logic
/// </summary>
public interface IBookingService
{
    Task<IEnumerable<BookingDto>> GetUserBookingsAsync(string userId);
    Task<BookingDto?> GetBookingByIdAsync(int id);
    Task<BookingDto> CreateBookingAsync(CreateBookingDto createBookingDto);
    Task<BookingDto> CancelBookingAsync(int id, string userId);
    Task<IEnumerable<AvailableTableDto>> GetAvailableTablesAsync(int locationId, DateTime date);
}