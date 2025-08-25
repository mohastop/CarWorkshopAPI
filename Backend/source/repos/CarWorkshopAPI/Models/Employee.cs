using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWorkshopAPI.Models;

public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int EmployeeID { get; set; } // Primary Key, auto-increment

    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }

    // Use values like: Mechanic, Receptionist, Supervisor, etc.
    public string? Type { get; set; }

    // Use values like: Active, Inactive, OnLeave
    public string? Status { get; set; }

    public DateTime? HireDate { get; set; }

    public string? Username { get; set; }
    public string? Password { get; set; }

    public DateTime? LastLogin { get; set; }
    public DateTime? LastPresentDate { get; set; }
}
