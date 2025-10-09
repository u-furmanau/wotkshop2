using System.ComponentModel.DataAnnotations;

namespace OfficeTableBooking.Models;

/// <summary>
/// Represents a booking for a table by a user
/// </summary>
public class Booking
{
    public int Id { get; set; }
    
    [Required]
    public int TableId { get; set; }
    
    [Required]
    [StringLength(100)]
    public string UserId { get; set; } = string.Empty; // Using string for simplicity instead of proper user management
    
    [Required]
    [StringLength(100)]
    public string UserName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string UserEmail { get; set; } = string.Empty;
    
    [Required]
    public DateTime StartTime { get; set; }
    
    [Required]
    public DateTime EndTime { get; set; }
    
    [StringLength(500)]
    public string? Notes { get; set; }
    
    public BookingStatus Status { get; set; } = BookingStatus.Active;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? CancelledAt { get; set; }
    
    // Navigation property
    public virtual Table Table { get; set; } = null!;
}

/// <summary>
/// Represents the status of a booking
/// </summary>
public enum BookingStatus
{
    Active = 1,
    Cancelled = 2,
    Completed = 3
}