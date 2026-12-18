using System.ComponentModel.DataAnnotations;
using AwesomeAssertions;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using UsedCarsClient.Ui.Models;

namespace UsedCarsClientTest.Ui;

public sealed class CarModelT {
   private static CarModel Valid() => new() {
      Manufacturer = "Fiat", Model = "500", Price = 18_900,
      PersonId = Guid.NewGuid(), ImageUrls = ["http://localhost/a.png"]
   };

   private static List<string> Invalid(CarModel model) {
      var results = new List<ValidationResult>();
      Validator.TryValidateObject(model, new ValidationContext(model), results, true);
      return results.SelectMany(r => r.MemberNames).ToList();
   }

   [Theory]
   [InlineData("", false)]
   [InlineData("A", true)]
   [InlineData("12345678901234567890123456789012345678901234567890", true)]
   [InlineData("123456789012345678901234567890123456789012345678901", false)]
   public void Manufacturer_1to50(string text, bool valid) {
      var model = Valid();
      model.Manufacturer = text;
      Invalid(model).Contains(nameof(CarModel.Manufacturer)).Should().Be(!valid);
   }

   [Theory]
   [InlineData(-1, false)]
   [InlineData(0, true)]
   [InlineData(null, true)]
   public void Price_optionalFromZero(int? price, bool valid) {
      var model = Valid();
      model.Price = price;
      Invalid(model).Contains(nameof(CarModel.Price)).Should().Be(!valid);
   }

   [Theory]
   [InlineData(0, false)]
   [InlineData(1, true)]
   [InlineData(8, true)]
   [InlineData(9, false)]
   public void Images_1to8(int count, bool valid) {
      var model = Valid();
      model.ImageUrls = [.. Enumerable.Range(1, count).Select(i => $"http://localhost/{i}.png")];
      Invalid(model).Contains(nameof(CarModel.ImageUrls)).Should().Be(!valid);
   }

   [Fact]
   public void Images_messageFollowsEachChange() {
      var model = Valid();
      model.ImageUrls = [];
      var form = new EditContext(model);
      using var services = new ServiceCollection().BuildServiceProvider();
      using var validation = form.EnableDataAnnotationsValidation(services);
      var field = form.Field(nameof(CarModel.ImageUrls));

      form.Validate();
      form.GetValidationMessages(field).Should()
         .Equal("Bitte mindestens 1 Bild und bis zu 8 Bilder hinzufügen.");

      model.ImageUrls.Add("http://localhost/a.png");
      form.NotifyFieldChanged(field);
      form.GetValidationMessages(field).Should().BeEmpty();

      model.ImageUrls.RemoveAt(0);
      form.NotifyFieldChanged(field);
      form.GetValidationMessages(field).Should().ContainSingle();
   }

   [Fact]
   public void Seller_isRequired() {
      var model = Valid();
      model.PersonId = null;
      Invalid(model).Should().Contain(nameof(CarModel.PersonId));
   }

   [Fact]
   public void ToDto_trimsAndKeepsImageOrder() {
      var model = Valid();
      model.Manufacturer = " Fiat ";
      model.ImageUrls = ["http://localhost/2.png", "http://localhost/1.png"];

      var dto = model.ToDto(Guid.Empty);

      dto.Manufacturer.Should().Be("Fiat");
      dto.ImageUrls.Should().Equal("http://localhost/2.png", "http://localhost/1.png");
   }
}
