using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VendingAPI.Models;

public class VendingMachine
{
    [Key]
    public int MachineID { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int PaymentTypeID { get; set; }
    public PaymentType PaymentType { get; set; } = null!;
    public decimal FullIncome { get; set; }
    
    public string SerialNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    
    public string? Manufacturer { get; set; }
    public DateTime ManufactureDate { get; set; }
    public DateTime DateOfCommissioning { get; set; }
    public DateTime? LastVerificationDate { get; set; }
    public int? VerificationInterval { get; set; }
    public int ResourceHours { get; set; }
    public DateTime DateOfNextFixing { get; set; }
    public int MaintenanceTimeHours { get; set; }
    
    public int StatusID { get; set; }
    public MachineStatus Status { get; set; } = null!;
    
    public int CountryID { get; set; }
    public Country Country { get; set; } = null!;
    
    public DateTime InventoryDate { get; set; }
    public int LastCheckedByUserID { get; set; }
    public User LastCheckedByUser { get; set; } = null!;
}