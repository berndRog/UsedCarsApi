using AwesomeAssertions;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;

namespace UsedCarsApiTest._1_DomainTests.Entities;

public sealed class CarUt {
   private static readonly DateTime UtcNow =
      new(2026, 9, 16, 12, 0, 0, DateTimeKind.Utc);

   [Fact]
   public void Create_validValues_normalizesText() {
      var result = Car.Create(
         Guid.NewGuid(), " Volkswagen ", " Golf ", 42_500, Guid.NewGuid(), [], UtcNow
      );

      result.IsSuccess.Should().BeTrue();
      result.Value.Manufacturer.Should().Be("Volkswagen");
      result.Value.Model.Should().Be("Golf");
      result.Value.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
   }

   [Fact]
   public void Create_imagePaths_positionsFollowList() {
      var car = Car.Create(
         Guid.NewGuid(), "Volkswagen", "Golf", null, Guid.NewGuid(),
         ["/a.png", "/b.png", "/c.png"], UtcNow
      ).Value;

      car.Images.Select(image => (image.ImageUrl, image.Position))
         .Should().Equal(("/a.png", 0), ("/b.png", 1), ("/c.png", 2));
   }

   [Fact]
   public void Update_imagePaths_replacesAllImages() {
      var car = Car.Create(
         Guid.NewGuid(), "Volkswagen", "Golf", null, Guid.NewGuid(),
         ["/a.png", "/b.png"], UtcNow
      ).Value;

      var result = car.Update("Volkswagen", "Golf", null, car.PersonId, ["/b.png"], UtcNow);

      result.IsSuccess.Should().BeTrue();
      car.Images.Select(image => (image.ImageUrl, image.Position))
         .Should().Equal(("/b.png", 0));
   }
}
