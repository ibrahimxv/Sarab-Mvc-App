using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class ShowCase : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public int DisplayOrder { get; set; }
}
