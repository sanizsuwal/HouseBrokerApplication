using HouseBrokerApplication.Models;
using System.ComponentModel.DataAnnotations;

public class PropertyListing
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string PropertyType { get; set; }

    [Required]
    public string Location { get; set; }

    public decimal Price { get; set; }
    public decimal CommissionAmount { get; set; }

    public string Features { get; set; }

    public string Description { get; set; }

    public string BrokerContact { get; set; }
    public string BrokerName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? ImageUrl { get; set; }
}
