using System.ComponentModel.DataAnnotations;

namespace DKPortfolio.Web.Data.Models;

public class ContactInfo
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(100)]
    public string? Instagram { get; set; }

    [MaxLength(200)]
    public string? AgencyName { get; set; }

    [MaxLength(200)]
    public string? AgencyEmail { get; set; }

    [MaxLength(50)]
    public string? PhoneNumber { get; set; }

    [MaxLength(500)]
    public string? ContactNote { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
