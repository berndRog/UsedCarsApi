using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;

namespace UsedCarsApi._4_Infrastructure.Persistence.Cars;

internal sealed class ConfigCarImage : IEntityTypeConfiguration<CarImage> {
   public void Configure(EntityTypeBuilder<CarImage> builder) {
      builder.ToTable("CarImage");
      builder.HasKey(image => image.Id);
      builder.Property(image => image.Id).ValueGeneratedNever();
      builder.Property(image => image.ImageUrl)
         .HasMaxLength(Car.ImageUrlMaxLength).IsRequired();
      builder.HasIndex(image => new { image.CarId, image.Position }).IsUnique();
   }
}
