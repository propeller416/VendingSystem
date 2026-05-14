using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class Sale
{
    [Key]
    public int SaleID { get; set; }
    public int MachineID { get; set; }
    public VendingMachine Machine { get; set; } = null!;
    public int ProductID { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal SaleSum { get; set; }
    public DateTime SaleDateTime { get; set; }
    public string PaymentType { get; set; } = string.Empty;
}