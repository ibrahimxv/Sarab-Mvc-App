using SarabMvcApp.Models;

namespace SarabMvcApp.ViewModels;

public class HomeViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<MenuItem> MenuItems { get; set; } = new();
    public List<MenuItemTag> MenuItemTags { get; set; } = new();
    public SpecialOffer? SpecialOffer { get; set; }
    public List<ShowCase> ShowCases { get; set; } = new();
    public List<History> Histories { get; set; } = new();
    public List<Chef> Chefs { get; set; } = new();
    public List<OpeningHour> OpeningHours { get; set; } = new();
    public List<FeedBack> FeedBacks { get; set; } = new();
    public Dictionary<string, string> SiteSettings { get; set; } = new();
}