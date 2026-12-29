using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class History : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Year { get; set; }
    public int DisplayOrder { get; set; }
}
