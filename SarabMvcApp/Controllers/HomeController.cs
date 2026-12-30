using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SarabMvcApp.Data;
using SarabMvcApp.Models;
using SarabMvcApp.ViewModels;
using System.Diagnostics;

namespace SarabMvcApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            HomeViewModel vm = new()
            {
                Categories = await _context.Categories
                    .Include(c => c.MenuItems)
                    .ToListAsync(),

                MenuItems = await _context.MenuItems
                    .Include(m => m.category)
                    .ToListAsync(),

                MenuItemTags = await _context.MenuItemTags
                    .Include(mt => mt.Tag)
                    .ToListAsync(),

                SpecialOffer = await _context.SpecialOffers
                    .FirstOrDefaultAsync(s => s.IsActive),

                ShowCases = await _context.ShowCases
                    .OrderBy(s => s.DisplayOrder)
                    .ToListAsync(),

                Histories = await _context.Histories
                    .OrderBy(h => h.DisplayOrder)
                    .ToListAsync(),

                Chefs = await _context.Chefs.ToListAsync(),

                OpeningHours = await _context.OpeningHours
                    .OrderBy(o => o.DisplayOrder)
                    .ToListAsync(),

                FeedBacks = await _context.FeedBacks.ToListAsync(),

                SiteSettings = await _context.SiteSettings
                    .ToDictionaryAsync(s => s.Key, s => s.Value)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(Reservation model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.UtcNow;
                _context.Reservations.Add(model);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Table reserved! We'll confirm via email shortly." });
            }

            return Json(new { success = false, message = "Please fill in all required reservation fields." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactUs model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.UtcNow;
                _context.ContactUs.Add(model);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Message sent! We'll reply within 2 hours." });
            }

            return Json(new { success = false, message = "Please fill in all required contact fields." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Json(new { success = false, message = "Please enter a valid email address." });
            }

            var normalizedEmail = email.Trim();
            bool exists = await _context.Subscribes.AnyAsync(s => s.Email == normalizedEmail);
            if (!exists)
            {
                _context.Subscribes.Add(new Subscribe
                {
                    Email = normalizedEmail,
                    SubscribedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Subscribed!" });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
