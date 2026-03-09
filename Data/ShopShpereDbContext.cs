using Microsoft.EntityFrameworkCore;

using ShopSphere.Models;

public class ShopShpereDbContext : DbContext
{
    public ShopShpereDbContext(DbContextOptions<ShopShpereDbContext> options)
        : base(options)
    {
    }

    // DbSets

    public DbSet<User> Users { get; set; }
    public DbSet<Seller> Sellers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<SellerStore> SellerStores { get; set; }
    public DbSet<ProductAttribute> ProductAttributes { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<PaymentReference> Payments { get; set; }
    public DbSet<Shipment> Shipments { get; set; }
    public DbSet<ReturnRequest> ReturnRequests { get; set; }
    public DbSet<Dispute> Disputes { get; set; }



}

    