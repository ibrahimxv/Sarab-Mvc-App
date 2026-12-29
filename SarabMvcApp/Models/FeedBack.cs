using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class FeedBack : BaseEntity
{
    public string CustomerName { get; set; } = null!;
    public string Role { get; set; } = null!;
    public string Comment { get; set; } = null!;
    public int Rating { get; set; }
    public string ImageUrl { get; set; } = null!;
}
