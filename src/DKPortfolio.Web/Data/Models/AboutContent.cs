using System.ComponentModel.DataAnnotations;

namespace DKPortfolio.Web.Data.Models;

public class AboutContent
{
    public int Id { get; set; }

    [MaxLength(5000)]
    public string Bio { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? DesignerStatement { get; set; }

    [MaxLength(500)]
    public string? PortraitImageUrl { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
