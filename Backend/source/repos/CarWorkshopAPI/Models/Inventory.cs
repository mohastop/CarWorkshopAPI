using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWorkshopAPI.Models;

public class Inventory
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int InventoryID { get; set; } 

    public string? Name { get; set; }
    public string? Description { get; set; }

    public string? Type { get; set; }

    
    public string? Unit { get; set; }

    public decimal Price { get; set; } 

    
    public string? Status { get; set; }
}
