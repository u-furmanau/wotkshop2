using OfficeTableBooking.DTOs;

namespace OfficeTableBooking.Services;

/// <summary>
/// Service interface for location business logic
/// </summary>
public interface ILocationService
{
    Task<IEnumerable<LocationSummaryDto>> GetAllLocationsAsync();
    Task<LocationDto?> GetLocationByIdAsync(int id);
    Task<IEnumerable<TableDto>> GetLocationTablesAsync(int locationId);
}