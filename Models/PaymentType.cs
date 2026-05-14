using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class PaymentType
{
    [Key]
    public int PaymentTypeID { get; set; }
    public string PaymentTypeName { get; set; } = string.Empty;
}