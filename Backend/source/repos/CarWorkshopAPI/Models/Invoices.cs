using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWorkshopAPI.Models;

public class Invoice
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int InvoiceID { get; set; }

    public DateTime? DateIssued { get; set; }
    public DateTime? DueDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Status { get; set; } // Paid, Unpaid, etc.
    public string? Notes { get; set; }

    public int CustomerID { get; set; } // Foreign Key
}
