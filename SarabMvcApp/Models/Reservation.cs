using SarabMvcApp.Models.Common;

namespace SarabMvcApp.Models;

public class Reservation : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string GuestCount { get; set; } = null!;
    public DateOnly ReservationDate { get; set; }
    public string Time { get; set; } = null!;
    public string? SpecialRequests { get; set; }
    public DateTime CreatedAt { get; set; }
}
