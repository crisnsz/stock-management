using Microsoft.EntityFrameworkCore;
using StockManagement.Application.Shared;
using StockManagement.Domain.Common;
using StockManagement.Domain.Entities;
using StockManagement.Domain.Enums;

namespace StockManagement.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ICurrentSession currentSession) : DbContext(options)
{
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();
    public DbSet<PaymentType> PaymentTypes => Set<PaymentType>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<InventoryLot> InventoryLots => Set<InventoryLot>();
    public DbSet<StockEntry> StockEntries => Set<StockEntry>();
    public DbSet<StockExit> StockExits => Set<StockExit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Code).HasMaxLength(40).IsRequired();
            entity.Property(x => x.ContactName).HasMaxLength(120);
            entity.Property(x => x.Phone).HasMaxLength(40);
            entity.Property(x => x.Email).HasMaxLength(120);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<UnitOfMeasure>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Code).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(200);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<PaymentType>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Code).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(200);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(x => x.Dni).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Username).HasMaxLength(50).IsRequired();
            entity.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Password).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(x => x.Code).HasMaxLength(60).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasOne(x => x.Supplier)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.UnitOfMeasure)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.UnitOfMeasureId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InventoryLot>(entity =>
        {
            entity.Property(x => x.LotNumber).HasMaxLength(80).IsRequired();
            entity.Property(x => x.QuantityAvailable).HasPrecision(18, 2);
            entity.HasIndex(x => x.LotNumber);
            entity.HasOne(x => x.Product)
                .WithMany(x => x.InventoryLots)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Supplier)
                .WithMany(x => x.InventoryLots)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockEntry>(entity =>
        {
            entity.Property(x => x.QuantityReceived).HasPrecision(18, 2);
            entity.Property(x => x.SupplierContactPerson).HasMaxLength(120);
            entity.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.InventoryLot).WithMany(x => x.StockEntries).HasForeignKey(x => x.InventoryLotId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.UnitOfMeasure).WithMany().HasForeignKey(x => x.UnitOfMeasureId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.EnteredByUser).WithMany().HasForeignKey(x => x.EnteredByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockExit>(entity =>
        {
            entity.Property(x => x.QuantityOut).HasPrecision(18, 2);
            entity.Property(x => x.AmountReceived).HasPrecision(18, 2);
            entity.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
            entity.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.InventoryLot).WithMany(x => x.StockExits).HasForeignKey(x => x.InventoryLotId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.UnitOfMeasure).WithMany().HasForeignKey(x => x.UnitOfMeasureId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.PaymentType).WithMany().HasForeignKey(x => x.PaymentTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ProcessedByUser).WithMany().HasForeignKey(x => x.ProcessedByUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { Id = 1, Name = "Distribuidora Central", Code = "DC", ContactName = "Marcos Ruiz", Phone = "555-0101", Email = "central@demo.local", Status = SupplierStatus.Active, CreatedAt = seedDate, CreatedByUserId = 1 },
            new Supplier { Id = 2, Name = "Bebidas del Norte", Code = "BN", ContactName = "Luisa Méndez", Phone = "555-0102", Email = "norte@demo.local", Status = SupplierStatus.Active, CreatedAt = seedDate, CreatedByUserId = 1 },
            new Supplier { Id = 3, Name = "Proveedor Histórico", Code = "PL", ContactName = "Carlos Pérez", Phone = "555-0103", Email = "historico@demo.local", Status = SupplierStatus.Inactive, CreatedAt = seedDate, CreatedByUserId = 1 });

        modelBuilder.Entity<UnitOfMeasure>().HasData(
            new UnitOfMeasure { Id = 1, Name = "Unidad", Code = "UND", Description = "Unidad individual", IsActive = true, CreatedAt = seedDate, CreatedByUserId = 1 },
            new UnitOfMeasure { Id = 2, Name = "Caja", Code = "CAJ", Description = "Caja", IsActive = true, CreatedAt = seedDate, CreatedByUserId = 1 },
            new UnitOfMeasure { Id = 3, Name = "Botella", Code = "BOT", Description = "Botella", IsActive = true, CreatedAt = seedDate, CreatedByUserId = 1 },
            new UnitOfMeasure { Id = 4, Name = "Paquete", Code = "PAQ", Description = "Paquete", IsActive = true, CreatedAt = seedDate, CreatedByUserId = 1 });

        modelBuilder.Entity<PaymentType>().HasData(
            new PaymentType { Id = 1, Name = "Efectivo", Code = "EFE", Description = "Pago en efectivo", IsActive = true, CreatedAt = seedDate, CreatedByUserId = 1 },
            new PaymentType { Id = 2, Name = "Tarjeta", Code = "TAR", Description = "Pago con tarjeta", IsActive = true, CreatedAt = seedDate, CreatedByUserId = 1 },
            new PaymentType { Id = 3, Name = "Transferencia", Code = "TRA", Description = "Pago por transferencia", IsActive = true, CreatedAt = seedDate, CreatedByUserId = 1 });

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Dni = "10000001", Username = "admin", FirstName = "Ana", LastName = "Administradora", Password = "admin123", Status = UserStatus.Active, CreatedAt = seedDate, CreatedByUserId = 1 },
            new User { Id = 2, Dni = "10000002", Username = "ventas", FirstName = "Diego", LastName = "Ventas", Password = "ventas123", Status = UserStatus.Active, CreatedAt = seedDate, CreatedByUserId = 1 });

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Code = "1-1", Name = "Arroz Premium", SupplierId = 1, UnitOfMeasureId = 2, Status = ProductStatus.Active, CreatedAt = seedDate, CreatedByUserId = 1 },
            new Product { Id = 2, Code = "1-2", Name = "Frijol Rojo", SupplierId = 1, UnitOfMeasureId = 2, Status = ProductStatus.Active, CreatedAt = seedDate, CreatedByUserId = 1 },
            new Product { Id = 3, Code = "2-3", Name = "Agua Mineral", SupplierId = 2, UnitOfMeasureId = 3, Status = ProductStatus.Active, CreatedAt = seedDate, CreatedByUserId = 1 },
            new Product { Id = 4, Code = "2-4", Name = "Jugo Tropical", SupplierId = 2, UnitOfMeasureId = 4, Status = ProductStatus.Discontinued, CreatedAt = seedDate, CreatedByUserId = 1 },
            new Product { Id = 5, Code = "1-5", Name = "Azúcar Morena", SupplierId = 1, UnitOfMeasureId = 1, Status = ProductStatus.Disabled, CreatedAt = seedDate, CreatedByUserId = 1 });

        modelBuilder.Entity<InventoryLot>().HasData(
            new InventoryLot { Id = 1, LotNumber = "LOTE-1-20260301090000", ProductId = 1, SupplierId = 1, QuantityAvailable = 42, ProductionDate = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), ExpirationDate = new DateTime(2027, 2, 1, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate, CreatedByUserId = 1 },
            new InventoryLot { Id = 2, LotNumber = "LOTE-2-20260301093000", ProductId = 2, SupplierId = 1, QuantityAvailable = 18, ProductionDate = new DateTime(2026, 2, 5, 0, 0, 0, DateTimeKind.Utc), ExpirationDate = new DateTime(2027, 2, 5, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate, CreatedByUserId = 1 },
            new InventoryLot { Id = 3, LotNumber = "LOTE-3-20260302100000", ProductId = 3, SupplierId = 2, QuantityAvailable = 70, ProductionDate = new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc), ExpirationDate = new DateTime(2026, 10, 10, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate, CreatedByUserId = 1 },
            new InventoryLot { Id = 4, LotNumber = "LOTE-4-20260302103000", ProductId = 4, SupplierId = 2, QuantityAvailable = 10, ProductionDate = new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc), ExpirationDate = new DateTime(2026, 8, 15, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate, CreatedByUserId = 1 });

        modelBuilder.Entity<StockEntry>().HasData(
            new StockEntry { Id = 1, ProductId = 1, InventoryLotId = 1, QuantityReceived = 50, UnitOfMeasureId = 2, EnteredByUserId = 1, SupplierId = 1, SupplierContactPerson = "Marcos Ruiz", EntryDate = new DateTime(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc), ProductionDate = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), ExpirationDate = new DateTime(2027, 2, 1, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate, CreatedByUserId = 1 },
            new StockEntry { Id = 2, ProductId = 2, InventoryLotId = 2, QuantityReceived = 20, UnitOfMeasureId = 2, EnteredByUserId = 1, SupplierId = 1, SupplierContactPerson = "Marcos Ruiz", EntryDate = new DateTime(2026, 3, 1, 9, 30, 0, DateTimeKind.Utc), ProductionDate = new DateTime(2026, 2, 5, 0, 0, 0, DateTimeKind.Utc), ExpirationDate = new DateTime(2027, 2, 5, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate, CreatedByUserId = 1 },
            new StockEntry { Id = 3, ProductId = 3, InventoryLotId = 3, QuantityReceived = 80, UnitOfMeasureId = 3, EnteredByUserId = 2, SupplierId = 2, SupplierContactPerson = "Luisa Méndez", EntryDate = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc), ProductionDate = new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc), ExpirationDate = new DateTime(2026, 10, 10, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate, CreatedByUserId = 2 },
            new StockEntry { Id = 4, ProductId = 4, InventoryLotId = 4, QuantityReceived = 15, UnitOfMeasureId = 4, EnteredByUserId = 2, SupplierId = 2, SupplierContactPerson = "Luisa Méndez", EntryDate = new DateTime(2026, 3, 2, 10, 30, 0, DateTimeKind.Utc), ProductionDate = new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc), ExpirationDate = new DateTime(2026, 8, 15, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate, CreatedByUserId = 2 });

        modelBuilder.Entity<StockExit>().HasData(
            new StockExit { Id = 1, ProductId = 1, InventoryLotId = 1, QuantityOut = 8, UnitOfMeasureId = 2, CustomerName = "Tienda López", PaymentTypeId = 1, AmountReceived = 320, ExitDate = new DateTime(2026, 3, 3, 11, 0, 0, DateTimeKind.Utc), ProcessedByUserId = 2, CreatedAt = seedDate, CreatedByUserId = 2 },
            new StockExit { Id = 2, ProductId = 3, InventoryLotId = 3, QuantityOut = 10, UnitOfMeasureId = 3, CustomerName = "Cafetería Centro", PaymentTypeId = 2, AmountReceived = 180, ExitDate = new DateTime(2026, 3, 4, 12, 15, 0, DateTimeKind.Utc), ProcessedByUserId = 2, CreatedAt = seedDate, CreatedByUserId = 2 },
            new StockExit { Id = 3, ProductId = 4, InventoryLotId = 4, QuantityOut = 5, UnitOfMeasureId = 4, CustomerName = "Minimercado Sur", PaymentTypeId = 3, AmountReceived = 90, ExitDate = new DateTime(2026, 3, 5, 15, 45, 0, DateTimeKind.Utc), ProcessedByUserId = 1, CreatedAt = seedDate, CreatedByUserId = 1 });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditInformation();
        return base.SaveChanges();
    }

    private void ApplyAuditInformation()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
                entry.Entity.CreatedByUserId = currentSession.UserId;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
                entry.Entity.UpdatedByUserId = currentSession.UserId;
            }
        }
    }
}




