using Microsoft.EntityFrameworkCore;
using VetImAPI.Entities;

namespace VetImAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Animal> Animals => Set<Animal>();
    public DbSet<Vaccine> Vaccines => Set<Vaccine>();
    public DbSet<Vaccination> Vaccinations => Set<Vaccination>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Владелец
        modelBuilder.Entity<Owner>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(30).IsRequired();
            e.Property(x => x.Address).HasMaxLength(300).IsRequired();
        });

        //Животное
        modelBuilder.Entity<Animal>(e =>
        {
            e.Property(x => x.Species).HasMaxLength(50).IsRequired();
            e.Property(x => x.Breed).HasMaxLength(100).IsRequired();
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Sex).HasConversion<string>().HasMaxLength(10);
            e.HasOne(x => x.Owner)
                .WithMany(o => o.Animals)
                .HasForeignKey(x => x.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        //Вакцина
        modelBuilder.Entity<Vaccine>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Disease).HasMaxLength(100).IsRequired();
        });

        //Прививка
        modelBuilder.Entity<Vaccination>(e =>
        {
            e.Property(x => x.Note).HasMaxLength(500);
            e.HasOne(x => x.Animal)
                .WithMany(a => a.Vaccinations)
                .HasForeignKey(x => x.AnimalId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Vaccine)
                .WithMany(v => v.Vaccinations)
                .HasForeignKey(x => x.VaccineId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
