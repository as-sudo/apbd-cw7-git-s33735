using Microsoft.EntityFrameworkCore;
using apbd_cw7_git_s33735.Models;


namespace apbd_cw7_git_s33735.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<MPCComponents> PCComponents { get; set; }
    public DbSet<MPCs> PCs { get; set; }
    public DbSet<MComponents> MComponents { get; set; }
    public DbSet<ComponentManufacturers> ComponentManufacturers { get; set; }
    public DbSet<ComponentTypes> ComponentTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {



        modelBuilder.Entity<MPCComponents>()
            .HasKey(pc => new { pc.IdPc, pc.CodeId });


        modelBuilder.Entity<ComponentTypes>().HasData(
            new ComponentTypes { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit" },
            new ComponentTypes { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentTypes { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );


        modelBuilder.Entity<ComponentManufacturers>().HasData(
            new ComponentManufacturers
            {
                Id = 1, Abbreviation = "INTL", FullName = "Intel Corporation",
                FoundationDate = new DateTime(1968, 7, 18)
            },
            new ComponentManufacturers
            {
                Id = 2, Abbreviation = "NVDA", FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            },
            new ComponentManufacturers
            {
                Id = 3, Abbreviation = "CRSL", FullName = "Crucial Technology",
                FoundationDate = new DateTime(1996, 9, 25)
            }
        );


        modelBuilder.Entity<MComponents>().HasData(
            new MComponents
            {
                Code = "CPU001    ", Name = "Core i7-13700K", Description = "High-end CPU",
                ComponentManufacturersId = 1, ComponentTypesId = 1
            },
            new MComponents
            {
                Code = "GPU001    ", Name = "RTX 4080", Description = "Powerful GPU", ComponentManufacturersId = 2,
                ComponentTypesId = 2
            },
            new MComponents
            {
                Code = "RAM001    ", Name = "Vengeance LPX 32GB", Description = "DDR4 RAM",
                ComponentManufacturersId = 3, ComponentTypesId = 3
            }
        );


        modelBuilder.Entity<MPCs>().HasData(
            new MPCs
            {
                Id = 1, Name = "Gaming Beast", Weight = 4.5f, Warranty = 24,
                CreatedAt = DateOnly.FromDateTime(DateTime.Now), Stock = 10
            },
            new MPCs
            {
                Id = 2, Name = "Office Workstation", Weight = 3.2f, Warranty = 12,
                CreatedAt = DateOnly.FromDateTime(DateTime.Now), Stock = 25
            },
            new MPCs
            {
                Id = 3, Name = "Render Station", Weight = 5.0f, Warranty = 36,
                CreatedAt = DateOnly.FromDateTime(DateTime.Now), Stock = 5
            }
        );


        modelBuilder.Entity<MPCComponents>().HasData(
            new MPCComponents { IdPc = 1, CodeId = "CPU001    ", Amount = 1 },
            new MPCComponents { IdPc = 1, CodeId = "GPU001    ", Amount = 1 },
            new MPCComponents { IdPc = 2, CodeId = "CPU001    ", Amount = 1 },
            new MPCComponents { IdPc = 3, CodeId = "RAM001    ", Amount = 4 }
        );


    }
}