using System.ComponentModel.DataAnnotations;

namespace OfficeTableBooking.Models;

/// <summary>
/// Represents a bookable table in an office location
/// </summary>
public class Table
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public int LocationId { get; set; }
    
    [Range(1, 20)]
    public int Capacity { get; set; }
    
    [StringLength(200)]
    public string? Description { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Location Location { get; set; } = null!;
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}