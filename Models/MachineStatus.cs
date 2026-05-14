using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class MachineStatus
{
    [Key]
    public int StatusID { get; set; }
    public string StatusName { get; set; } = string.Empty;
}