using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SarabMvcApp.Areas.Admin.ViewModels;
using SarabMvcApp.Data;

namespace SarabMvcApp.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        DashboardViewModel vm = new()
        {
            CategoryCount = await _context.Categories.CountAsync(),
            MenuItemCount = await _context.MenuItems.CountAsync(),
            ReservationCount = await _context.Reservations.CountAsync(),
            MessageCount = await _context.ContactUs.CountAsync(),
            SubscriberCount = await _context.Subscribes.CountAsync(),
            ChefCount = await _context.Chefs.CountAsync(),
            RecentReservations = await _context.Reservations
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(vm);
    }
}

