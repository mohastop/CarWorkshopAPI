using System.ComponentModel.DataAnnotations;

namespace CarWorkshopAPI.Models;

public class CustomerCar
{
    [Key] 
    public int CarID { get; set; }

    public int CustomerID { get; set; }
    public string? LicensePlate { get; set; }
    public string? PlateType { get; set; }
    public string? Make { get; set; }
    public string? Model { get; set; }
    public int Year { get; set; }
    public string? VIN { get; set; }
    public string? Color { get; set; }
    public string? EngineType { get; set; }
    public string? TransmissionType { get; set; }
    public string? Status { get; set; }
    public DateTime? WarrantyStartDate { get; set; }
    public DateTime? WarrantyEndDate { get; set; }
    public int? WarrantyMaxMileage { get; set; }
}
