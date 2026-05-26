using Microsoft.EntityFrameworkCore;
using ShippingAPI.Models;

namespace ShippingAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<POItem> POItems => Set<POItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // PurchaseOrder
        modelBuilder.Entity<PurchaseOrder>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.PONumber).IsRequired().HasMaxLength(20);
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne(x => x.Vendor)
             .WithMany(v => v.PurchaseOrders)
             .HasForeignKey(x => x.VendorId);
        });

        // POItem — TotalPrice is computed, not stored
        modelBuilder.Entity<POItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Quantity).HasColumnType("decimal(18,4)");
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            e.Ignore(x => x.TotalPrice);
            e.HasOne(x => x.PurchaseOrder)
             .WithMany(p => p.Items)
             .HasForeignKey(x => x.PurchaseOrderId);
            e.HasOne(x => x.Material)
             .WithMany(m => m.POItems)
             .HasForeignKey(x => x.MaterialId);
        });

        // Seed data
        modelBuilder.Entity<Vendor>().HasData(
            new Vendor { Id = 1, Name = "شرکت تأمین‌کننده آلفا", Email = "alpha@example.com", Phone = "021-11223344", Address = "تهران، خیابان صنعت، پلاک ۱۲" },
            new Vendor { Id = 2, Name = "بازرگانی بتا", Email = "beta@example.com", Phone = "031-55667788", Address = "اصفهان، خیابان امام، پلاک ۵" }
        );

        modelBuilder.Entity<Material>().HasData(
            new Material { Id = 1, Name = "HFO (Heavy Fuel Oil)", Unit = "MT" },
            new Material { Id = 2, Name = "MGO (Marine Gas Oil)", Unit = "MT" },
            new Material { Id = 3, Name = "VLSFO (Very Low Sulphur Fuel Oil)", Unit = "MT" }
        );
    }
}
