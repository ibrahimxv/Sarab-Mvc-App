using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class MenuItemTag : BaseEntity
{
    public Guid MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public Guid TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}
