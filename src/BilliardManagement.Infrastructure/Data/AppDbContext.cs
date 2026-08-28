using BilliardManagement.Domain.Entities;
using BilliardManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<BilliardTable> BilliardTables => Set<BilliardTable>();
    public DbSet<TableSession> TableSessions => Set<TableSession>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<StockImport> StockImports => Set<StockImport>();
    public DbSet<StockImportItem> StockImportItems => Set<StockImportItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Username).HasMaxLength(50).IsRequired();
            e.Property(x => x.Email).HasMaxLength(100);
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Role).HasConversion<string>();
        });

        // BilliardTable
        modelBuilder.Entity<BilliardTable>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TableNumber).HasMaxLength(10).IsRequired();
            e.Property(x => x.HourlyRate).HasColumnType("decimal(18,2)");
            e.Property(x => x.Status).HasConversion<string>();
            e.Property(x => x.TableType).HasConversion<string>();
        });

        // TableSession
        modelBuilder.Entity<TableSession>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TableAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.FoodAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne(x => x.Table).WithMany(x => x.Sessions).HasForeignKey(x => x.TableId);
            e.HasOne(x => x.OpenedByUser).WithMany().HasForeignKey(x => x.OpenedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // Reservation
        modelBuilder.Entity<Reservation>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.CustomerName).HasMaxLength(100).IsRequired();
            e.Property(x => x.CustomerPhone).HasMaxLength(20).IsRequired();
            e.Property(x => x.DepositAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne(x => x.Table).WithMany(x => x.Reservations).HasForeignKey(x => x.TableId);
        });

        // ProductCategory
        modelBuilder.Entity<ProductCategory>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
        });

        // Product
        modelBuilder.Entity<Product>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Category).WithMany(x => x.Products).HasForeignKey(x => x.CategoryId);
        });

        // OrderItem
        modelBuilder.Entity<OrderItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Session).WithMany(x => x.OrderItems).HasForeignKey(x => x.SessionId);
            e.HasOne(x => x.Product).WithMany(x => x.OrderItems).HasForeignKey(x => x.ProductId);
        });

        // Employee
        modelBuilder.Entity<Employee>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            e.HasOne(x => x.User).WithOne(x => x.Employee).HasForeignKey<Employee>(x => x.UserId);
        });

        // Shift
        modelBuilder.Entity<Shift>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
        });

        // WorkSchedule
        modelBuilder.Entity<WorkSchedule>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne(x => x.Employee).WithMany(x => x.WorkSchedules).HasForeignKey(x => x.EmployeeId);
            e.HasOne(x => x.Shift).WithMany(x => x.WorkSchedules).HasForeignKey(x => x.ShiftId);
        });

        // Invoice
        modelBuilder.Entity<Invoice>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.SessionAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.FoodAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.DiscountAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.FinalAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.PaymentMethod).HasConversion<string>();
            e.HasOne(x => x.Session).WithOne(x => x.Invoice).HasForeignKey<Invoice>(x => x.SessionId);
            e.HasOne(x => x.Cashier).WithMany().HasForeignKey(x => x.CashierId).OnDelete(DeleteBehavior.Restrict);
        });

        // StockImport
        modelBuilder.Entity<StockImport>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.SupplierName).HasMaxLength(200).IsRequired();
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // StockImportItem
        modelBuilder.Entity<StockImportItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            e.Property(x => x.LineAmount).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.StockImport).WithMany(x => x.Items).HasForeignKey(x => x.StockImportId);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var adminId = new Guid("11111111-1111-1111-1111-111111111111");
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = adminId,
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Email = "admin@billiard.com",
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        // Seed 8 tables
        for (int i = 1; i <= 8; i++)
        {
            modelBuilder.Entity<BilliardTable>().HasData(new BilliardTable
            {
                Id = Guid.NewGuid(),
                TableNumber = $"B{i:D2}",
                TableType = i <= 6 ? TableType.Standard : TableType.VIP,
                HourlyRate = i <= 6 ? 30000 : 50000,
                Status = TableStatus.Available,
                Description = i <= 6 ? "Bàn tiêu chuẩn" : "Bàn VIP",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }

        // Seed shifts
        modelBuilder.Entity<Shift>().HasData(
            new Shift { Id = new Guid("22222222-2222-2222-2222-222222222221"), Name = "Ca sáng", StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(14, 0), CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Shift { Id = new Guid("22222222-2222-2222-2222-222222222222"), Name = "Ca chiều", StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(22, 0), CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Shift { Id = new Guid("22222222-2222-2222-2222-222222222223"), Name = "Ca tối", StartTime = new TimeOnly(22, 0), EndTime = new TimeOnly(6, 0), CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // Seed product categories
        var catDrinkId = new Guid("33333333-3333-3333-3333-333333333331");
        var catSnackId = new Guid("33333333-3333-3333-3333-333333333332");
        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory { Id = catDrinkId, Name = "Đồ uống", IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new ProductCategory { Id = catSnackId, Name = "Đồ ăn vặt", IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // Seed products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = Guid.NewGuid(), CategoryId = catDrinkId, Name = "Nước ngọt Pepsi", Price = 15000, Unit = "lon", Stock = 100, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = Guid.NewGuid(), CategoryId = catDrinkId, Name = "Bia Tiger", Price = 25000, Unit = "lon", Stock = 100, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = Guid.NewGuid(), CategoryId = catDrinkId, Name = "Nước suối", Price = 10000, Unit = "chai", Stock = 200, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = Guid.NewGuid(), CategoryId = catSnackId, Name = "Hướng dương", Price = 20000, Unit = "gói", Stock = 50, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = Guid.NewGuid(), CategoryId = catSnackId, Name = "Mực khô", Price = 35000, Unit = "gói", Stock = 30, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
