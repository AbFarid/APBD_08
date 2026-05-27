using APBD_08.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_08.Data;

// ReSharper disable once InconsistentNaming
public class AppDbContext : DbContext {

    protected AppDbContext() { }
    public AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<PC> PCs { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {

        modelBuilder.Entity<PC>(e => {
            e.HasKey(pc => pc.Id);
            e.Property(pc => pc.Name).HasMaxLength(50);
            e.Property(pc => pc.Weight).HasColumnType("float(5)");
            e.Property(pc => pc.CreatedAt).HasColumnType("datetime");

            e.ToTable("PCs");

            e.HasData(
                new PC { Id = 1, Name = "Gaming Is Cancelled Due To RAMpocalypse 9000", Weight = 5.5, Warranty = 36, CreatedAt = new DateTime(2026, 1, 10, 9, 0, 0),  Stock = 7 },
                new PC { Id = 2, Name = "Token Guzzler AI Pro Ultra Max 980Z",          Weight = 12.0, Warranty = 24, CreatedAt = new DateTime(2026, 3,  5, 14, 0, 0), Stock = 2 },
                new PC { Id = 3, Name = "Three-Random-Letters Tek 山寨 Turbo Mini",     Weight = 0.75,  Warranty = 1,  CreatedAt = new DateTime(2026, 4, 20, 11, 0, 0), Stock = 15 }
            );
        });

        modelBuilder.Entity<PCComponent>(e => {
            e.HasKey(pcc => new {pcc.PCId, pcc.ComponentCode});
            e.Property(pcc => pcc.ComponentCode).HasMaxLength(10);

            e.ToTable("PCComponents");

            e.HasOne(pcc => pcc.PC)
             .WithMany(pc => pc.PCComponents)
             .HasForeignKey(pcc => pcc.PCId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(pcc => pcc.Component)
             .WithMany(c => c.PCComponents)
             .HasForeignKey(pcc => pcc.ComponentCode)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasData(
                new PCComponent { PCId = 1, ComponentCode = "CPU-I9-14K", Amount = 1 },
                new PCComponent { PCId = 1, ComponentCode = "GPU-4060TI", Amount = 1 },
                new PCComponent { PCId = 1, ComponentCode = "RAM-8GDDR5", Amount = 1 },
                new PCComponent { PCId = 2, ComponentCode = "CPU-TR7970", Amount = 2 },
                new PCComponent { PCId = 2, ComponentCode = "GPU-RTX490", Amount = 1 },
                new PCComponent { PCId = 2, ComponentCode = "RAM-256D5K", Amount = 4 },
                new PCComponent { PCId = 3, ComponentCode = "CPU-N150-I", Amount = 1 },
                new PCComponent { PCId = 3, ComponentCode = "RAM-16DDR4", Amount = 2 }
            );
        });

        modelBuilder.Entity<Component>(e => {
            e.HasKey(c => c.Code);
            e.Property(c => c.Code).HasMaxLength(10);
            e.Property(c => c.Name).HasMaxLength(300);

            e.ToTable("Components");

            e.HasData(
                new Component { Code = "CPU-I9-14K", Name = "Intel Core i9-14900K",        Description = "High-end desktop CPU",               ComponentManufacturerId = 1, ComponentTypeId = 1 },
                new Component { Code = "GPU-4060TI", Name = "NVIDIA RTX 4060 Ti",          Description = "Mid-range gaming GPU",               ComponentManufacturerId = 2, ComponentTypeId = 2 },
                new Component { Code = "RAM-8GDDR5", Name = "Kingston Fury DDR5 8GB",      Description = "Single DDR5 stick, all that's left", ComponentManufacturerId = 3, ComponentTypeId = 3 },
                new Component { Code = "CPU-TR7970", Name = "AMD Threadripper 7970X",      Description = "High-core-count workstation CPU",    ComponentManufacturerId = 4, ComponentTypeId = 1 },
                new Component { Code = "GPU-RTX490", Name = "NVIDIA RTX 4090",             Description = "Flagship GPU, stolen from gamers",   ComponentManufacturerId = 2, ComponentTypeId = 2 },
                new Component { Code = "RAM-256D5K", Name = "Kingston Fury DDR5 64GB",     Description = "64GB DDR5 module, hoarded in bulk",  ComponentManufacturerId = 3, ComponentTypeId = 3 },
                new Component { Code = "CPU-N150-I", Name = "Intel N150",                  Description = "Low-power mini PC CPU",              ComponentManufacturerId = 1, ComponentTypeId = 1 },
                new Component { Code = "RAM-16DDR4", Name = "Kingston ValueRAM DDR4 16GB", Description = "Basic DDR4 module",                  ComponentManufacturerId = 3, ComponentTypeId = 3 }
            );
        });

        modelBuilder.Entity<ComponentType>(e => {
            e.HasKey(ct => ct.Id);
            e.Property(ct => ct.Abbreviation).HasMaxLength(30);
            e.Property(ct => ct.Name).HasMaxLength(150);

            e.ToTable("ComponentTypes");

            e.HasData(
                new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit" },
                new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Processing Unit" },
                new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
            );
        });

        modelBuilder.Entity<ComponentManufacturer>(e => {
            e.HasKey(cm => cm.Id);
            e.Property(cm => cm.Abbreviation).HasMaxLength(30);
            e.Property(cm => cm.FullName).HasMaxLength(300);
            e.Property(cm => cm.FoundationDate).HasColumnType("date");

            e.ToTable("ComponentManufacturers");

            e.HasData(
                new ComponentManufacturer { Id = 1, Abbreviation = "Intel",    FullName = "Intel Corporation",           FoundationDate = new DateOnly(1968, 7,  18) },
                new ComponentManufacturer { Id = 2, Abbreviation = "NVIDIA",   FullName = "NVIDIA Corporation",          FoundationDate = new DateOnly(1993, 4,   5) },
                new ComponentManufacturer { Id = 3, Abbreviation = "Kingston", FullName = "Kingston Technology",         FoundationDate = new DateOnly(1987, 10, 17) },
                new ComponentManufacturer { Id = 4, Abbreviation = "AMD",      FullName = "Advanced Micro Devices, Inc", FoundationDate = new DateOnly(1969, 5,   1) }
            );
        });
    }

}
