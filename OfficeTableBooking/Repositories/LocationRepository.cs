using Microsoft.EntityFrameworkCore;
using OfficeTableBooking.Data;
using OfficeTableBooking.Models;

namespace OfficeTableBooking.Repositories;

/// <summary>
/// Repository implementation for Location entity operations
/// </summary>
public class LocationRepository : ILocationRepository
{
    private readonly BookingDbContext _context;
    private readonly ILogger<LocationRepository> _logger;

    public LocationRepository(BookingDbContext context, ILogger<LocationRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Location>> GetAllAsync()
    {
        try
        {
            _logger.LogDebug("Retrieving all locations");
            return await _context.Locations
                .OrderBy(l => l.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all locations");
            throw;
        }
    }

    public async Task<Location?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogDebug("Retrieving location with ID: {LocationId}", id);
            return await _context.Locations
                .FirstOrDefaultAsync(l => l.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving location with ID: {LocationId}", id);
            throw;
        }
    }

    public async Task<Location?> GetByIdWithTablesAsync(int id)
    {
        try
        {
            _logger.LogDebug("Retrieving location with tables for ID: {LocationId}", id);
            return await _context.Locations
                .Include(l => l.Tables.Where(t => t.IsActive))
                .FirstOrDefaultAsync(l => l.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving location with tables for ID: {LocationId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Location>> GetWithTableCountAsync()
    {
        try
        {
            _logger.LogDebug("Retrieving locations with table counts");
            return await _context.Locations
                .Include(l => l.Tables.Where(t => t.IsActive))
                .OrderBy(l => l.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving locations with table counts");
            throw;
        }
    }
}