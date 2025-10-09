using OfficeTableBooking.DTOs;
using OfficeTableBooking.Repositories;

namespace OfficeTableBooking.Services;

/// <summary>
/// Service implementation for location business logic
/// </summary>
public class LocationService : ILocationService
{
    private readonly ILocationRepository _locationRepository;
    private readonly ITableRepository _tableRepository;
    private readonly ILogger<LocationService> _logger;

    public LocationService(
        ILocationRepository locationRepository,
        ITableRepository tableRepository,
        ILogger<LocationService> logger)
    {
        _locationRepository = locationRepository;
        _tableRepository = tableRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<LocationSummaryDto>> GetAllLocationsAsync()
    {
        _logger.LogDebug("Getting all locations with table counts");
        var locations = await _locationRepository.GetWithTableCountAsync();
        
        return locations.Select(location => new LocationSummaryDto
        {
            Id = location.Id,
            Name = location.Name,
            Address = location.Address,
            TableCount = location.Tables.Count
        });
    }

    public async Task<LocationDto?> GetLocationByIdAsync(int id)
    {
        _logger.LogDebug("Getting location by ID: {LocationId}", id);
        var location = await _locationRepository.GetByIdWithTablesAsync(id);
        
        if (location == null)
        {
            return null;
        }

        return new LocationDto
        {
            Id = location.Id,
            Name = location.Name,
            Description = location.Description,
            Address = location.Address,
            Tables = location.Tables.Select(table => new TableDto
            {
                Id = table.Id,
                Name = table.Name,
                LocationId = table.LocationId,
                LocationName = location.Name,
                Capacity = table.Capacity,
                Description = table.Description,
                IsActive = table.IsActive
            }).ToList()
        };
    }

    public async Task<IEnumerable<TableDto>> GetLocationTablesAsync(int locationId)
    {
        _logger.LogDebug("Getting tables for location: {LocationId}", locationId);
        var tables = await _tableRepository.GetByLocationIdAsync(locationId);
        
        return tables.Select(table => new TableDto
        {
            Id = table.Id,
            Name = table.Name,
            LocationId = table.LocationId,
            LocationName = table.Location.Name,
            Capacity = table.Capacity,
            Description = table.Description,
            IsActive = table.IsActive
        });
    }
}