using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class Subscribe : BaseEntity
{
    public string Email { get; set; } = null!;
    public DateTime SubscribedAt { get; set; }
}
