using AwesomeAssertions;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;

namespace UsedCarsApiTest._1_DomainTests.Entities;

public sealed class CarUt {
   private static readonly DateTime UtcNow =
      new(2026, 9, 16, 12, 0, 0, DateTimeKind.Utc);

   [Fact]
   public void Create_validValues_normalizesText() {
      var result = Car.Create(
         Guid.NewGuid(), " Volkswagen ", " Golf ", 42_500, Guid.NewGuid(), UtcNow
      );

      result.IsSuccess.Should().BeTrue();
      result.Value.Manufacturer.Should().Be("Volkswagen");
      result.Value.Model.Should().Be("Golf");
      result.Value.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
   }

   [Fact]
   public void AddImage_twice_preservesOrder() {
      var car = Car.Create(
         Guid.NewGuid(), "Volkswagen", "Golf", null, Guid.NewGuid(), UtcNow
      ).Value;

      car.AddImage("http://localhost/first.png", UtcNow);
      car.AddImage("http://localhost/second.png", UtcNow);

      car.Images.OrderBy(image => image.Position)
         .Select(image => image.ImageUrl)
         .Should().Equal(
            "http://localhost/first.png",
            "http://localhost/second.png"
         );
   }
}
