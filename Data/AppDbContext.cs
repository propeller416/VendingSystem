using Microsoft.EntityFrameworkCore;
using VendingAPI.Models;

namespace VendingAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<MachineStatus> MachineStatuses => Set<MachineStatus>();
    public DbSet<PaymentType> PaymentTypes => Set<PaymentType>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<VendingMachine> VendingMachines => Set<VendingMachine>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<Maintenance> Maintenances => Set<Maintenance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(10, 2);
        modelBuilder.Entity<VendingMachine>().Property(v => v.FullIncome).HasPrecision(15, 2);
        modelBuilder.Entity<Sale>().Property(s => s.SaleSum).HasPrecision(10, 2);

        modelBuilder.Entity<VendingMachine>()
            .HasIndex(v => v.SerialNumber)
            .IsUnique();
        
        modelBuilder.Entity<VendingMachine>()
            .HasIndex(v => v.InventoryNumber)
            .IsUnique();
    }
}