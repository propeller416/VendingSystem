using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class Country
{
    [Key]
    public int CountryID { get; set; }
    public string CountryName { get; set; } = string.Empty;
}