using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class Maintenance
{
    [Key]
    public int NoteID { get; set; }
    public int MachineID { get; set; }
    public VendingMachine Machine { get; set; } = null!;
    public DateTime MaintenanceDate { get; set; }
    public string? Description { get; set; }
    public string? Problems { get; set; }
    public int DoneByUserID { get; set; }
    public User DoneByUser { get; set; } = null!;
}