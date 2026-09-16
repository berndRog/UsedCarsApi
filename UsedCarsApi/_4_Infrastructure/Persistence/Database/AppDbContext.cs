using Microsoft.EntityFrameworkCore;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;
using UsedCarsApi._3_Core.People._3_Domain.Entities;
using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;
using UsedCarsApi._4_Infrastructure.Persistence.Converters;
using UsedCarsApi._4_Infrastructure.Persistence.Cars;
using UsedCarsApi._4_Infrastructure.Persistence.People;
using UsedCarsApi._4_Infrastructure.Persistence.TDrives;

namespace UsedCarsApi._4_Infrastructure.Persistence.Database;

public sealed class AppDbContext(
   DbContextOptions<AppDbContext> options
) : DbContext(options) {
   public DbSet<Person> People => Set<Person>();
   public DbSet<Car> Cars => Set<Car>();
   public DbSet<CarImage> CarImages => Set<CarImage>();
   public DbSet<TDrive> TDrives => Set<TDrive>();

   protected override void OnModelCreating(ModelBuilder modelBuilder) {
      var utcConverter = new UtcDateTimeConverter();
      modelBuilder.ApplyConfiguration(new ConfigPerson(utcConverter));
      modelBuilder.ApplyConfiguration(new ConfigCar(utcConverter));
      modelBuilder.ApplyConfiguration(new ConfigCarImage());
      modelBuilder.ApplyConfiguration(new ConfigTDrive(utcConverter));
      base.OnModelCreating(modelBuilder);
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - AppDbContext bildet People, Cars, CarImages und TDrives relational ab.
 * - Bildbytes bleiben außerhalb der Datenbank im Dateisystem.
 * - IEntityTypeConfiguration hält EF-Core-Details aus der Domain-Entität heraus.
 */
