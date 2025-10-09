using System.ComponentModel.DataAnnotations;

namespace OfficeTableBooking.Models;

/// <summary>
/// Represents an office location that contains multiple tables
/// </summary>
public class Location
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public virtual ICollection<Table> Tables { get; set; } = new List<Table>();
}