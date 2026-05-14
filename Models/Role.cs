using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class Role
{
    [Key]
    public int RoleID { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public List<User> Users { get; set; } = new();
}