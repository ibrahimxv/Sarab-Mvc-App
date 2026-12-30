using SarabMvcApp.Models;

namespace SarabMvcApp.Areas.Admin.ViewModels;

public class DashboardViewModel
{
    public int CategoryCount { get; set; }
    public int MenuItemCount { get; set; }
    public int ReservationCount { get; set; }
    public int MessageCount { get; set; }
    public int SubscriberCount { get; set; }
    public int ChefCount { get; set; }
    public List<Reservation> RecentReservations { get; set; } = new();
}

