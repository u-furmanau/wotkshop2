using Microsoft.AspNetCore.Mvc;
using OfficeTableBooking.Services;

namespace OfficeTableBooking.Controllers;

/// <summary>
/// API controller for managing office locations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _locationService;
    private readonly ILogger<LocationsController> _logger;

    public LocationsController(ILocationService locationService, ILogger<LocationsController> logger)
    {
        _locationService = locationService;
        _logger = logger;
    }

    /// <summary>
    /// Get all office locations with table counts
    /// </summary>
    /// <returns>List of all office locations</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllLocations()
    {
        try
        {
            _logger.LogInformation("Getting all locations");
            var locations = await _locationService.GetAllLocationsAsync();
            return Ok(locations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all locations");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving locations");
        }
    }

    /// <summary>
    /// Get a specific location by ID with its tables
    /// </summary>
    /// <param name="id">The location ID</param>
    /// <returns>The location details with tables</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetLocationById(int id)
    {
        try
        {
            _logger.LogInformation("Getting location with ID: {LocationId}", id);
            var location = await _locationService.GetLocationByIdAsync(id);
            
            if (location == null)
            {
                _logger.LogWarning("Location with ID: {LocationId} not found", id);
                return NotFound($"Location with ID {id} not found");
            }

            return Ok(location);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting location with ID: {LocationId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the location");
        }
    }

    /// <summary>
    /// Get all tables for a specific location
    /// </summary>
    /// <param name="id">The location ID</param>
    /// <returns>List of tables in the location</returns>
    [HttpGet("{id:int}/tables")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetLocationTables(int id)
    {
        try
        {
            _logger.LogInformation("Getting tables for location with ID: {LocationId}", id);
            var tables = await _locationService.GetLocationTablesAsync(id);
            return Ok(tables);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting tables for location with ID: {LocationId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the location tables");
        }
    }
}
