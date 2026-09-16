using AwesomeAssertions;
using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;

namespace UsedCarsApiTest._1_DomainTests.Entities;

public sealed class TDriveUt {
   private static readonly DateTime UtcNow =
      new(2026, 9, 16, 12, 0, 0, DateTimeKind.Utc);

   [Fact]
   public void Create_utcStart_succeeds() {
      var result = TDrive.Create(
         Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), UtcNow, false, UtcNow
      );

      result.IsSuccess.Should().BeTrue();
      result.Value.Start.Kind.Should().Be(DateTimeKind.Utc);
   }

   [Fact]
   public void Create_unspecifiedStart_fails() {
      var unspecified = DateTime.SpecifyKind(UtcNow, DateTimeKind.Unspecified);

      var result = TDrive.Create(
         Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), unspecified, false, UtcNow
      );

      result.IsFailure.Should().BeTrue();
      result.Error.Code.Should().Be("tdrive.start_not_utc");
   }
}
