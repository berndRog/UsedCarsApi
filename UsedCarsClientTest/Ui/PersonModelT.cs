using System.ComponentModel.DataAnnotations;
using AwesomeAssertions;
using UsedCarsClient.Ui.Models;

namespace UsedCarsClientTest.Ui;

public sealed class PersonModelT {
   private static PersonModel Valid() => new() { FirstName = "Ada", LastName = "Lovelace" };

   private static List<string> Invalid(PersonModel model) {
      var results = new List<ValidationResult>();
      Validator.TryValidateObject(model, new ValidationContext(model), results, true);
      return results.SelectMany(r => r.MemberNames).ToList();
   }

   [Theory]
   [InlineData("A", false)]
   [InlineData("Al", true)]
   [InlineData("12345678901234567890123456789012345678901234567890", true)]
   [InlineData("123456789012345678901234567890123456789012345678901", false)]
   [InlineData(null, false)]
   public void FirstName_2to50(string? name, bool valid) {
      var model = Valid();
      model.FirstName = name;
      Invalid(model).Contains(nameof(PersonModel.FirstName)).Should().Be(!valid);
   }

   [Theory]
   [InlineData("a@b", false)]
   [InlineData("a@b.de", true)]
   [InlineData("ada lovelace@example.org", false)]
   [InlineData("", true)]
   [InlineData(null, true)]
   public void Email_optionalWithDotInDomain(string? email, bool valid) {
      var model = Valid();
      model.Email = email;
      Invalid(model).Contains(nameof(PersonModel.Email)).Should().Be(!valid);
   }

   [Theory]
   [InlineData("123456", false)]
   [InlineData("1234567", true)]
   [InlineData("+49 (30) 123/45-6.7", true)]
   [InlineData("123456789012345", true)]
   [InlineData("1234567890123456", false)]
   [InlineData("49+301234567", false)]
   [InlineData("030 1234567 x", false)]
   [InlineData(null, true)]
   public void Phone_7to15Digits(string? phone, bool valid) {
      var model = Valid();
      model.Phone = phone;
      Invalid(model).Contains(nameof(PersonModel.Phone)).Should().Be(!valid);
   }

   [Fact]
   public void ToDto_trimsAndSendsEmptyAsNull() {
      var model = new PersonModel {
         FirstName = " Ada ", LastName = "Lovelace ", Email = "  ", Phone = "", ImageUrl = null
      };

      var dto = model.ToDto(Guid.Empty);

      dto.FirstName.Should().Be("Ada");
      dto.LastName.Should().Be("Lovelace");
      dto.Email.Should().BeNull();
      dto.Phone.Should().BeNull();
      dto.ImageUrl.Should().BeNull();
   }
}
