using Microsoft.EntityFrameworkCore;
using CarWorkshopAPI.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerCar> CustomerCars { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Inventory> Inventory { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<TaskService> Tasks { get; set; }
    public DbSet<TaskLine> TaskLines { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceLine> InvoiceLines { get; set; }
    public DbSet<CustomerContact> CustomerContacts { get; set; }
    public DbSet<InventoryGroup> InventoryGroups { get; set; }
    public DbSet<InventoryGroupItem> InventoryGroupItems { get; set; }
    public DbSet<Attendance> Attendances { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InventoryGroupItem>()
            .HasKey(igi => new { igi.InventoryID, igi.GroupID });
    }
}
