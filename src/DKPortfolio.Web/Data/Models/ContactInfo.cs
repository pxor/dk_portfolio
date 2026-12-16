using System.ComponentModel.DataAnnotations;

namespace DKPortfolio.Web.Data.Models;

public class ContactInfo
{
    public int Id { get; set; }

    [MaxLength(200), EmailAddress]
    public string? Email { get; set; }

    [MaxLength(100), RegularExpression(@"^@?[A-Za-z0-9._]{1,30}$", ErrorMessage = "Use the handle only, e.g. dk.atelier.")]
    public string? Instagram { get; set; }

    [MaxLength(200)]
    public string? AgencyName { get; set; }

    [MaxLength(200), EmailAddress]
    public string? AgencyEmail { get; set; }

    [MaxLength(50), RegularExpression(@"^[0-9+()\-.\s]{3,50}$", ErrorMessage = "Enter a valid phone number.")]
    public string? PhoneNumber { get; set; }

    [MaxLength(500)]
    public string? ContactNote { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
