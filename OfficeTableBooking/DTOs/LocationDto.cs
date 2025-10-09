namespace OfficeTableBooking.DTOs;

/// <summary>
/// Data transfer object for Location information
/// </summary>
public class LocationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public List<TableDto> Tables { get; set; } = new();
}

/// <summary>
/// Simplified location DTO for listing
/// </summary>
public class LocationSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int TableCount { get; set; }
}