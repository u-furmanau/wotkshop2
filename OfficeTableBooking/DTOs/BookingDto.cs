using System.ComponentModel.DataAnnotations;
using OfficeTableBooking.Models;

namespace OfficeTableBooking.DTOs;

/// <summary>
/// Data transfer object for Booking information
/// </summary>
public class BookingDto
{
    public int Id { get; set; }
    public int TableId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Notes { get; set; }
    public BookingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
}

/// <summary>
/// DTO for creating a new booking
/// </summary>
public class CreateBookingDto
{
    [Required]
    public int TableId { get; set; }
    
    [Required]
    [StringLength(100)]
    public string UserId { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string UserName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string UserEmail { get; set; } = string.Empty;
    
    [Required]
    public DateTime StartTime { get; set; }
    
    [Required]
    public DateTime EndTime { get; set; }
    
    [StringLength(500)]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for booking availability request
/// </summary>
public class AvailabilityRequestDto
{
    [Required]
    public int LocationId { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
}