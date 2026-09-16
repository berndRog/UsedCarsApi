using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;
using UsedCarsApi._3_Core.People._3_Domain.Entities;
using UsedCarsApi._4_Infrastructure.Persistence.Converters;

namespace UsedCarsApi._4_Infrastructure.Persistence.Cars;

internal sealed class ConfigCar(
   UtcDateTimeConverter utcDateTimeConverter
) : IEntityTypeConfiguration<Car> {
   public void Configure(EntityTypeBuilder<Car> builder) {
      builder.ToTable("Car");
      builder.HasKey(car => car.Id);
      builder.Property(car => car.Id).ValueGeneratedNever();
      builder.Property(car => car.Manufacturer)
         .HasMaxLength(Car.TextMaxLength).IsRequired();
      builder.Property(car => car.Model)
         .HasMaxLength(Car.TextMaxLength).IsRequired();
      builder.Property(car => car.CreatedAt)
         .HasConversion(utcDateTimeConverter).IsRequired();
      builder.Property(car => car.UpdatedAt)
         .HasConversion(utcDateTimeConverter).IsRequired();
      builder.Ignore(car => car.DisplayName);

      builder.HasOne<Person>()
         .WithMany()
         .HasForeignKey(car => car.PersonId)
         .OnDelete(DeleteBehavior.Restrict);
      builder.HasMany(car => car.Images)
         .WithOne()
         .HasForeignKey(image => image.CarId)
         .OnDelete(DeleteBehavior.Cascade);
      builder.Navigation(car => car.Images)
         .UsePropertyAccessMode(PropertyAccessMode.Field);

      builder.HasIndex(car => car.PersonId);
      builder.HasIndex(car => new { car.Manufacturer, car.Model });
   }
}
