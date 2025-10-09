using Microsoft.EntityFrameworkCore;
using OfficeTableBooking.Data;
using OfficeTableBooking.Models;

namespace OfficeTableBooking.Repositories;

/// <summary>
/// Repository implementation for Booking entity operations
/// </summary>
public class BookingRepository : IBookingRepository
{
    private readonly BookingDbContext _context;
    private readonly ILogger<BookingRepository> _logger;

    public BookingRepository(BookingDbContext context, ILogger<BookingRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Booking>> GetByUserIdAsync(string userId)
    {
        try
        {
            _logger.LogDebug("Retrieving bookings for user: {UserId}", userId);
            return await _context.Bookings
                .Include(b => b.Table)
                    .ThenInclude(t => t.Location)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookings for user: {UserId}", userId);
            throw;
        }
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogDebug("Retrieving booking with ID: {BookingId}", id);
            return await _context.Bookings
                .Include(b => b.Table)
                    .ThenInclude(t => t.Location)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving booking with ID: {BookingId}", id);
            throw;
        }
    }

    public async Task<Booking> CreateAsync(Booking booking)
    {
        try
        {
            _logger.LogDebug("Creating new booking for user: {UserId}, table: {TableId}", booking.UserId, booking.TableId);
            booking.CreatedAt = DateTime.UtcNow;
            booking.Status = BookingStatus.Active;
            
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            
            // Load the related entities for the return value
            await _context.Entry(booking)
                .Reference(b => b.Table)
                .LoadAsync();
            await _context.Entry(booking.Table)
                .Reference(t => t.Location)
                .LoadAsync();
            
            _logger.LogInformation("Created booking with ID: {BookingId} for user: {UserId}", booking.Id, booking.UserId);
            return booking;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking for user: {UserId}, table: {TableId}", booking.UserId, booking.TableId);
            throw;
        }
    }

    public async Task<Booking> UpdateAsync(Booking booking)
    {
        try
        {
            _logger.LogDebug("Updating booking with ID: {BookingId}", booking.Id);
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Updated booking with ID: {BookingId}", booking.Id);
            return booking;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating booking with ID: {BookingId}", booking.Id);
            throw;
        }
    }

    public async Task<bool> HasActiveBookingAsync(string userId)
    {
        try
        {
            _logger.LogDebug("Checking for active bookings for user: {UserId}", userId);
            return await _context.Bookings
                .AnyAsync(b => b.UserId == userId && b.Status == BookingStatus.Active);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking active bookings for user: {UserId}", userId);
            throw;
        }
    }

    public async Task<IEnumerable<Booking>> GetTableBookingsAsync(int tableId, DateTime startDate, DateTime endDate)
    {
        try
        {
            _logger.LogDebug("Retrieving bookings for table {TableId} between {StartDate} and {EndDate}", tableId, startDate, endDate);
            return await _context.Bookings
                .Where(b => b.TableId == tableId && 
                           b.Status == BookingStatus.Active &&
                           b.StartTime < endDate &&
                           b.EndTime > startDate)
                .OrderBy(b => b.StartTime)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookings for table {TableId} between {StartDate} and {EndDate}", tableId, startDate, endDate);
            throw;
        }
    }

    public async Task<bool> IsTableAvailableAsync(int tableId, DateTime startTime, DateTime endTime, int? excludeBookingId = null)
    {
        try
        {
            _logger.LogDebug("Checking availability for table {TableId} from {StartTime} to {EndTime}", tableId, startTime, endTime);
            
            var query = _context.Bookings
                .Where(b => b.TableId == tableId && 
                           b.Status == BookingStatus.Active &&
                           b.StartTime < endTime &&
                           b.EndTime > startTime);

            if (excludeBookingId.HasValue)
            {
                query = query.Where(b => b.Id != excludeBookingId.Value);
            }

            var hasConflict = await query.AnyAsync();
            return !hasConflict;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking availability for table {TableId} from {StartTime} to {EndTime}", tableId, startTime, endTime);
            throw;
        }
    }
}