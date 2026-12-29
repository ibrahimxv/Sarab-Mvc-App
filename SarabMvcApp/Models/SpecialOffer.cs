using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class SpecialOffer : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }
    public DateTime EndsAt { get; set; }
    public bool IsActive { get; set; }
}
