using System.ComponentModel.DataAnnotations;

namespace SarabMvcApp.Models;

public class SiteSetting
{
    public int Id { get; set; }
    [Key]
    public string Key { get; set; } = null!;
    public string Value { get; set; } = null!;
}
