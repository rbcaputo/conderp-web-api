using CondERP.Data.Models;
using CondERP.Domains.Companies.Customers.Models;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Domains.Notifications.Models;
using CondERP.Domains.Orders.Buys.Models;
using CondERP.Domains.Orders.Production.Models;
using CondERP.Domains.Orders.Sales.Models;
using CondERP.Domains.Personnel.Users.Models;
using CondERP.Domains.Stock.Organics.Models;
using CondERP.Domains.Stock.Packaging.Models;
using CondERP.Domains.Stock.Products.Models;
using Microsoft.EntityFrameworkCore;

namespace CondERP.Data
{
  public class DataContext(DbContextOptions<DataContext> dbContextOptions) : DbContext(dbContextOptions)
  {
    // Domain entity sets.
    public DbSet<BuyModel> Buys { get; set; }
    public DbSet<CustomerModel> Customers { get; set; }
    public DbSet<NotificationModel> Notifications { get; set; }
    public DbSet<OrganicModel> Organics { get; set; }
    public DbSet<PackagingModel> Packagings { get; set; }
    public DbSet<ProductModel> Products { get; set; }
    public DbSet<ProductionModel> Productions { get; set; }
    public DbSet<SaleModel> Sales { get; set; }
    public DbSet<SupplierModel> Suppliers { get; set; }
    public DbSet<UserModel> Users { get; set; }

    // Join table sets.
    public DbSet<UserNotificationModel> UserNotifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<BuyModel>(b =>
      {

        b.HasOne(b => b.Supplier)
          .WithMany()
          .HasForeignKey(b => b.SupplierPublicId)
          .HasPrincipalKey(s => s.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        b.HasIndex(b => b.PublicId).IsUnique();
        b.Property(b => b.OpenDate).HasColumnType("date");
        b.Property(b => b.CloseDate).HasColumnType("date");
        b.Property(b => b.Price).HasColumnType("decimal(7,2)");
      });
      modelBuilder.Entity<CustomerModel>(c =>
      {
        c.HasIndex(c => c.PublicId).IsUnique();
        c.HasAlternateKey(c => c.PublicId);
        c.HasIndex(c => c.Cnpj).IsUnique();
      });
      modelBuilder.Entity<NotificationModel>(n =>
      {
        n.HasIndex(n => n.PublicId).IsUnique();
        n.Property(n => n.SendDate).HasColumnType("date");
      });
      modelBuilder.Entity<OrganicModel>(o =>
      {
        o.HasOne(o => o.Supplier)
          .WithMany()
          .HasForeignKey(o => o.SupplierPublicId)
          .HasPrincipalKey(s => s.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        o.HasOne(o => o.Organic)
          .WithMany()
          .HasForeignKey(o => o.OrganicPublicId)
          .HasPrincipalKey(o => o.PublicId)
          .OnDelete(DeleteBehavior.NoAction);
        o.HasIndex(o => o.PublicId).IsUnique();
        o.HasAlternateKey(o => o.PublicId);
        o.Property(o => o.ReceiptDate).HasColumnType("date");
        o.Property(o => o.ProcessDate).HasColumnType("date");
      });
      modelBuilder.Entity<PackagingModel>(p =>
      {
        p.HasOne(p => p.Supplier)
          .WithMany()
          .HasForeignKey(p => p.SupplierPublicId)
          .HasPrincipalKey(s => s.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        p.HasIndex(p => p.PublicId).IsUnique();
        p.HasAlternateKey(p => p.PublicId);
        p.Property(p => p.ReceiptDate).HasColumnType("date");
      });
      modelBuilder.Entity<ProductModel>(p =>
      {
        p.HasOne(p => p.Organic)
          .WithMany()
          .HasForeignKey(p => p.OrganicPublicId)
          .HasPrincipalKey(o => o.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        p.HasOne(p => p.Packaging)
          .WithMany()
          .HasForeignKey(p => p.PackagingPublicId)
          .HasPrincipalKey(p => p.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        p.HasIndex(p => p.PublicId).IsUnique();
        p.HasAlternateKey(p => p.PublicId);
        p.Property(p => p.PackingDate).HasColumnType("date");
        p.Property(p => p.ExpirationDate).HasColumnType("date");
      });
      modelBuilder.Entity<ProductionModel>(p =>
      {
        p.HasOne(p => p.Organic)
          .WithMany()
          .HasForeignKey(p => p.OrganicPublicId)
          .HasPrincipalKey(o => o.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        p.HasOne(p => p.Packaging)
          .WithMany()
          .HasForeignKey(p => p.PackagingPublicId)
          .HasPrincipalKey(p => p.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        p.HasIndex(p => p.PublicId).IsUnique();
        p.HasAlternateKey(p => p.PublicId);
        p.Property(p => p.OpenDate).HasColumnType("date");
        p.Property(p => p.CloseDate).HasColumnType("date");
      });
      modelBuilder.Entity<SaleModel>(s =>
      {
        s.HasOne(s => s.Customer)
          .WithMany()
          .HasForeignKey(s => s.CustomerPublicId)
          .HasPrincipalKey(c => c.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        s.HasOne(s => s.Product)
          .WithMany()
          .HasForeignKey(s => s.ProductPublicId)
          .HasPrincipalKey(p => p.PublicId)
          .OnDelete(DeleteBehavior.SetNull);
        s.HasIndex(s => s.PublicId).IsUnique();
        s.Property(s => s.OpenDate).HasColumnType("date");
        s.Property(s => s.CloseDate).HasColumnType("date");
        s.Property(s => s.Price).HasColumnType("decimal(7,2)");
      });
      modelBuilder.Entity<SupplierModel>(s =>
      {
        s.HasIndex(s => s.PublicId).IsUnique();
        s.HasAlternateKey(s => s.PublicId);
        s.HasIndex(s => s.Cnpj).IsUnique();
      });
      modelBuilder.Entity<UserModel>(u =>
      {
        u.HasIndex(u => u.PublicId).IsUnique();
        u.HasAlternateKey(u => u.PublicId);
        u.HasIndex(u => u.Cpf).IsUnique();
        u.HasIndex(u => u.Email).IsUnique();
      });

      modelBuilder.Entity<UserNotificationModel>(un =>
      {
        un.HasKey(un => un.Id);
        un.HasOne(un => un.Notification)
          .WithMany(n => n.UserNotifications)
          .HasForeignKey(n => n.NotificationId)
          .OnDelete(DeleteBehavior.NoAction);
        un.HasOne(un => un.User)
          .WithMany(un => un.UserNotifications)
          .HasForeignKey(un => un.UserId)
          .OnDelete(DeleteBehavior.SetNull);
        un.HasIndex(un => new { un.UserId, un.Seen });
      });

      base.OnModelCreating(modelBuilder);
    }
  }
}
