using OfficeTableBooking.Models;

namespace OfficeTableBooking.Repositories;

/// <summary>
/// Repository interface for Location entity operations
/// </summary>
public interface ILocationRepository
{
    Task<IEnumerable<Location>> GetAllAsync();
    Task<Location?> GetByIdAsync(int id);
    Task<Location?> GetByIdWithTablesAsync(int id);
    Task<IEnumerable<Location>> GetWithTableCountAsync();
}