using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext (DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<MenuItemTag> MenuItemTags { get; set; }
    public DbSet<Chef> Chefs { get; set; }
    public DbSet<FeedBack> FeedBacks { get; set; }
    public DbSet<History> Histories { get; set; }
    public DbSet<OpeningHour> OpeningHours { get; set; }
    public DbSet<ShowCase> ShowCases { get; set; }
    public DbSet<SiteSetting> SiteSettings { get; set; }
    public DbSet<SpecialOffer> SpecialOffers { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<ContactUs> ContactUs { get; set; }
    public DbSet<Subscribe> Subscribes { get; set; }
    public DbSet<BlogPost> BlogPosts { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
