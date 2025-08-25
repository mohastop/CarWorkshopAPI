using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWorkshopAPI.Models;

public class TaskLine
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TaskLineID { get; set; }

    public int TaskID { get; set; }
    public int InventoryID { get; set; }
    public int EmployeeID { get; set; }

    public decimal Quantity { get; set; }
    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
