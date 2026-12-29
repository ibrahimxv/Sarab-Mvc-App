using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public List<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
