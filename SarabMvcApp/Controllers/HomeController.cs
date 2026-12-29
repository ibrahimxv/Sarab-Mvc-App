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
