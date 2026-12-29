using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class BlogPost : BaseEntity
{
    public string Title { get; set; } = null!;
    public string PostTag { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public string Author { get; set; } = null!;
    public int CommentCount { get; set; }
    public string Content { get; set; } = null!;
    public DateTime PublishedAt { get; set; }
}
