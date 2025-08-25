using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWorkshopAPI.Models;

public class TaskService
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TaskID { get; set; }

    public int ProjectID { get; set; }
    public int CustomerID { get; set; }
    public int CarID { get; set; }

    public string? Name { get; set; }
    public string? Description { get; set; }

    public string? Status { get; set; }

    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    public DateTime? ReceivedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    public string? DelayReason { get; set; }
}
