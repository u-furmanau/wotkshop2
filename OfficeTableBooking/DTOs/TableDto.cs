namespace OfficeTableBooking.DTOs;

/// <summary>
/// Data transfer object for Table information
/// </summary>
public class TableDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for available table with booking information
/// </summary>
public class AvailableTableDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string? Description { get; set; }
    public bool IsAvailable { get; set; }
    public List<BookingSlotDto> UnavailableSlots { get; set; } = new();
}

/// <summary>
/// Represents a time slot that's unavailable
/// </summary>
public class BookingSlotDto
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}