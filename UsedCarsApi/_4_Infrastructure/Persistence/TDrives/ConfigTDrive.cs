using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;
using UsedCarsApi._3_Core.People._3_Domain.Entities;
using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;
using UsedCarsApi._4_Infrastructure.Persistence.Converters;

namespace UsedCarsApi._4_Infrastructure.Persistence.TDrives;

internal sealed class ConfigTDrive(
   UtcDateTimeConverter utcDateTimeConverter
) : IEntityTypeConfiguration<TDrive> {
   public void Configure(EntityTypeBuilder<TDrive> builder) {
      builder.ToTable("TDrive");
      builder.HasKey(tDrive => tDrive.Id);
      builder.Property(tDrive => tDrive.Id).ValueGeneratedNever();
      builder.Property(tDrive => tDrive.Start)
         .HasConversion(utcDateTimeConverter).IsRequired();
      builder.Property(tDrive => tDrive.CreatedAt)
         .HasConversion(utcDateTimeConverter).IsRequired();
      builder.Property(tDrive => tDrive.UpdatedAt)
         .HasConversion(utcDateTimeConverter).IsRequired();

      builder.HasOne<Person>().WithMany()
         .HasForeignKey(tDrive => tDrive.PersonId)
         .OnDelete(DeleteBehavior.Restrict);
      builder.HasOne<Car>().WithMany()
         .HasForeignKey(tDrive => tDrive.CarId)
         .OnDelete(DeleteBehavior.Restrict);

      builder.HasIndex(tDrive => tDrive.PersonId);
      builder.HasIndex(tDrive => tDrive.CarId);
      builder.HasIndex(tDrive => new {
         tDrive.PersonId, tDrive.CarId, tDrive.Start
      }).IsUnique();
   }
}
