using System.ComponentModel.DataAnnotations;

namespace DKPortfolio.Web.Data.Models;

public class Collection
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Range(1900, 2200)]
    public int Year { get; set; } = DateTime.UtcNow.Year;

    [Required, RegularExpression("^(SS|AW|RS|PF)$", ErrorMessage = "Pick a valid season.")]
    public string Season { get; set; } = "SS"; // SS or AW

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? CoverImageUrl { get; set; }

    public bool IsPublished { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<CollectionItem> Items { get; set; } = [];
}
