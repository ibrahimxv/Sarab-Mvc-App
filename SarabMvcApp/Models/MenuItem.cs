using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class MenuItem : BaseEntity
{
    public string Title { get; set; } = null!;
    public double Ratings { get; set; }
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public int Calories { get; set; }
    public int PrepTime { get; set; }
    public string? Badge { get; set; }
    public string ImageUrl { get; set; } = null!;
    public int ReviewCount { get; set; }

    public Guid CategoryId { get; set; }
    public Category category { get; set; } = null!;
}
