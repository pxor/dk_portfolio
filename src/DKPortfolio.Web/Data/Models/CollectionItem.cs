using System.ComponentModel.DataAnnotations;

namespace DKPortfolio.Web.Data.Models;

public class CollectionItem
{
    public int Id { get; set; }

    public int CollectionId { get; set; }
    public Collection Collection { get; set; } = null!;

    [Required, MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public int Order { get; set; } = 0;
}
