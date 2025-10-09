using Microsoft.EntityFrameworkCore;
using OfficeTableBooking.Data;
using OfficeTableBooking.Models;

namespace OfficeTableBooking.Repositories;

/// <summary>
/// Repository implementation for Table entity operations
/// </summary>
public class TableRepository : ITableRepository
{
    private readonly BookingDbContext _context;
    private readonly ILogger<TableRepository> _logger;

    public TableRepository(BookingDbContext context, ILogger<TableRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Table>> GetByLocationIdAsync(int locationId)
    {
        try
        {
            _logger.LogDebug("Retrieving tables for location ID: {LocationId}", locationId);
            return await _context.Tables
                .Include(t => t.Location)
                .Where(t => t.LocationId == locationId && t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tables for location ID: {LocationId}", locationId);
            throw;
        }
    }

    public async Task<Table?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogDebug("Retrieving table with ID: {TableId}", id);
            return await _context.Tables
                .Include(t => t.Location)
                .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving table with ID: {TableId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Table>> GetAvailableTablesAsync(int locationId, DateTime date)
    {
        try
        {
            _logger.LogDebug("Retrieving available tables for location {LocationId} on {Date}", locationId, date.Date);
            
            var startOfDay = date.Date;
            var endOfDay = date.Date.AddDays(1);

            return await _context.Tables
                .Include(t => t.Location)
                .Include(t => t.Bookings.Where(b => 
                    b.Status == BookingStatus.Active &&
                    b.StartTime < endOfDay &&
                    b.EndTime > startOfDay))
                .Where(t => t.LocationId == locationId && t.IsActive)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving available tables for location {LocationId} on {Date}", locationId, date.Date);
            throw;
        }
    }
}