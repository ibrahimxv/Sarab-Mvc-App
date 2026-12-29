using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class OpeningHour : BaseEntity
{
    public string DayRange { get; set; } = null!;
    public bool IsClosed { get; set; }
    public string TimeRange { get; set; } = null!;
    public int DisplayOrder { get; set; }
}
