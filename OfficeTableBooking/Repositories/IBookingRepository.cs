using OfficeTableBooking.Models;

namespace OfficeTableBooking.Repositories;

/// <summary>
/// Repository interface for Booking entity operations
/// </summary>
public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetByUserIdAsync(string userId);
    Task<Booking?> GetByIdAsync(int id);
    Task<Booking> CreateAsync(Booking booking);
    Task<Booking> UpdateAsync(Booking booking);
    Task<bool> HasActiveBookingAsync(string userId);
    Task<IEnumerable<Booking>> GetTableBookingsAsync(int tableId, DateTime startDate, DateTime endDate);
    Task<bool> IsTableAvailableAsync(int tableId, DateTime startTime, DateTime endTime, int? excludeBookingId = null);
}