using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class User
{
    [Key]
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int RoleID { get; set; }
    public Role Role { get; set; } = null!;
}