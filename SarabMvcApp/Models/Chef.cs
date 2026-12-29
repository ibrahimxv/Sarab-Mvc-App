using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class Chef : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string Role { get; set; } = null!;
    public int ExperienceYears { get; set; }
    public string ImageUrl { get; set; } = null!;
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TwitterUrl { get; set; }
}
