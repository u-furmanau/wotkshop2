using OfficeTableBooking.Models;

namespace OfficeTableBooking.Repositories;

/// <summary>
/// Repository interface for Table entity operations
/// </summary>
public interface ITableRepository
{
    Task<IEnumerable<Table>> GetByLocationIdAsync(int locationId);
    Task<Table?> GetByIdAsync(int id);
    Task<IEnumerable<Table>> GetAvailableTablesAsync(int locationId, DateTime date);
}