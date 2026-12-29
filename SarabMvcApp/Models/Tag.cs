using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class Tag : BaseEntity
{
    public string Name { get; set; } = null!;
    public List<MenuItemTag> menuItemTags { get; set; } = new List<MenuItemTag>();
}
