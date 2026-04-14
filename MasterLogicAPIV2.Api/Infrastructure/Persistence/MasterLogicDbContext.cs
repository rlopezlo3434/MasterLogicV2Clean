using MasterLogicAPIV2.Domain.Catalog.Entities;
using MasterLogicAPIV2.Domain.Common;
using MasterLogicAPIV2.Domain.Configuration.Entities;
using MasterLogicAPIV2.Domain.Logistics.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterLogicAPIV2.Infrastructure.Persistence
{
    public class MasterLogicDbContext : DbContext
    {
        public MasterLogicDbContext(DbContextOptions<MasterLogicDbContext> options) : base(options)
        {
        }

        public DbSet<Site> Sites => Set<Site>();
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<SubWarehouse> SubWarehouses => Set<SubWarehouse>();
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<WarehouseProduct> WarehouseProducts => Set<WarehouseProduct>();
        public DbSet<ParameterGroup> ParameterGroups => Set<ParameterGroup>();
        public DbSet<Parameter> Parameters => Set<Parameter>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Site>(entity =>
            {
                entity.ToTable("Sites");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id");
                entity.Property(x => x.Code).HasColumnName("Code");
                entity.Property(x => x.Name).HasColumnName("Name");
            });

            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.ToTable("Warehouses");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id");
                entity.Property(x => x.SiteCode).HasColumnName("SiteCode");
                entity.Property(x => x.Code).HasColumnName("Code");
                entity.Property(x => x.Name).HasColumnName("Name");
                entity.HasIndex(x => x.SiteCode);
            });

            modelBuilder.Entity<SubWarehouse>(entity =>
            {
                entity.ToTable("SubWarehouses");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id");
                entity.Property(x => x.WarehouseCode).HasColumnName("WarehouseCode");
                entity.Property(x => x.Type).HasColumnName("Type");
                entity.Property(x => x.Code).HasColumnName("Code");
                entity.Property(x => x.Name).HasColumnName("Name");
                entity.Property(x => x.Area).HasColumnName("Area");
                entity.Property(x => x.Capacity).HasColumnName("Capacity");

                ConfigureAuditable(entity);

                entity.HasIndex(x => x.Code).IsUnique();
                entity.HasIndex(x => x.WarehouseCode);
            });

            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("Locations");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id");
                entity.Property(x => x.SubWarehouseId).HasColumnName("SubWarehouseId");
                entity.Property(x => x.Code).HasColumnName("Code");
                entity.Property(x => x.Name).HasColumnName("Name");

                ConfigureAuditable(entity);

                entity.HasOne(x => x.SubWarehouse)
                    .WithMany(x => x.Locations)
                    .HasForeignKey(x => x.SubWarehouseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => new { x.SubWarehouseId, x.Code });
                entity.HasIndex(x => x.Code).IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id");
                entity.Property(x => x.Code).HasColumnName("Code");
                entity.Property(x => x.LegacyCode).HasColumnName("LegacyCode");
                entity.Property(x => x.Description).HasColumnName("Description");
                entity.Property(x => x.Type).HasColumnName("Type");
                entity.Property(x => x.IsUnipar).HasColumnName("IsUnipar");
                entity.Property(x => x.ProductWeight).HasColumnName("ProductWeight").HasPrecision(10, 3);
                entity.Property(x => x.SaleWeight).HasColumnName("SaleWeight").HasPrecision(10, 3);
                entity.Property(x => x.CubicMeters).HasColumnName("CubicMeters").HasPrecision(10, 3);
                entity.Property(x => x.Ean).HasColumnName("Ean");
                entity.Property(x => x.ObsStatus).HasColumnName("ObsStatus");
                entity.Property(x => x.IsActive).HasColumnName("IsActive");

                entity.HasIndex(x => x.Code).IsUnique();
                entity.HasIndex(x => x.LegacyCode);
                entity.HasIndex(x => x.Ean);
            });

            modelBuilder.Entity<WarehouseProduct>(entity =>
            {
                entity.ToTable("WarehouseProducts");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id");
                entity.Property(x => x.SubWarehouseId).HasColumnName("SubWarehouseId");
                entity.Property(x => x.ProductSapCode).HasColumnName("ProductSapCode");

                ConfigureAuditable(entity);

                entity.HasOne(x => x.SubWarehouse)
                    .WithMany()
                    .HasForeignKey(x => x.SubWarehouseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ParameterGroup>(entity =>
            {
                entity.ToTable("ParameterGroups");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id");
                entity.Property(x => x.Name).HasColumnName("Name");

                ConfigureAuditable(entity);
            });

            modelBuilder.Entity<Parameter>(entity =>
            {
                entity.ToTable("Parameters");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("Id");
                entity.Property(x => x.ParameterGroupId).HasColumnName("ParameterGroupId");
                entity.Property(x => x.Description).HasColumnName("Description");
                entity.Property(x => x.Value1).HasColumnName("Value1");
                entity.Property(x => x.Value2).HasColumnName("Value2");
                entity.Property(x => x.Value3).HasColumnName("Value3");

                ConfigureAuditable(entity);
            });
        }

        private static void ConfigureAuditable<TEntity>(EntityTypeBuilder<TEntity> entity)
            where TEntity : AuditableEntity
        {
            entity.Property(x => x.IsActive).HasColumnName("IsActive");
            entity.Property(x => x.CreatedAt).HasColumnName("CreatedAt");
            entity.Property(x => x.CreatedBy).HasColumnName("CreatedBy");
            entity.Property(x => x.ModifiedAt).HasColumnName("ModifiedAt");
            entity.Property(x => x.ModifiedBy).HasColumnName("ModifiedBy");
        }
    }
}


