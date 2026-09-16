using System.Net;
using System.Net.Http.Json;
using AwesomeAssertions;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.People._2_Application.Dtos;
using UsedCarsApiTest.TestInfrastructure;

namespace UsedCarsApiTest._5_ApiTests;

public sealed class CarsControllerE2eT : TestBaseEndToEnd {
   private const string PeopleUrl = "/usedcarsapi/v1/people";
   private const string CarsUrl = "/usedcarsapi/v1/cars";
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

   [Fact]
   public async Task CreateAsync_validSeller_createsCarWithoutJsonImages() {
      var person = await CreatePersonAsync();
      var request = NewCar(person.Id) with {
         ImageUrls = ["content://media/external/images/media/42"]
      };

      var response = await Client.PostAsJsonAsync(CarsUrl, request, _ct);
      var actual = await response.Content.ReadFromJsonAsync<CarDto>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.Created);
      actual.Should().NotBeNull();
      actual!.PersonId.Should().Be(person.Id);
      actual.ImageUrls.Should().BeEmpty();
   }

   [Fact]
   public async Task CreateAsync_unknownSeller_returnsBadRequest() {
      var response = await Client.PostAsJsonAsync(
         CarsUrl, NewCar(Guid.NewGuid()), _ct
      );

      response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
   }

   [Fact]
   public async Task GetCarsAsync_returnsOneToManyRelationship() {
      var seller = await CreatePersonAsync();
      var otherSeller = await CreatePersonAsync("Grace", "Hopper");
      var first = await CreateCarAsync(seller.Id, "Golf");
      var second = await CreateCarAsync(seller.Id, "Passat");
      await CreateCarAsync(otherSeller.Id, "Mokka");

      var response = await Client.GetAsync(
         $"{PeopleUrl}/{seller.Id}/cars", _ct
      );
      var cars = await response.Content.ReadFromJsonAsync<List<CarDto>>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      cars!.Select(car => car.Id).Should().BeEquivalentTo([first.Id, second.Id]);
   }

   [Fact]
   public async Task DeletePersonAsync_withOfferedCar_returnsConflict() {
      var seller = await CreatePersonAsync();
      await CreateCarAsync(seller.Id, "Golf");

      var response = await Client.DeleteAsync($"{PeopleUrl}/{seller.Id}", _ct);

      response.StatusCode.Should().Be(HttpStatusCode.Conflict);
   }

   private async Task<PersonDto> CreatePersonAsync(
      string firstName = "Ada",
      string lastName = "Lovelace"
   ) {
      var request = new PersonDto(
         Guid.NewGuid(), firstName, lastName, null, null, null
      );
      var response = await Client.PostAsJsonAsync(PeopleUrl, request, _ct);
      response.EnsureSuccessStatusCode();
      return (await response.Content.ReadFromJsonAsync<PersonDto>(_ct))!;
   }

   private async Task<CarDto> CreateCarAsync(Guid personId, string model) {
      var response = await Client.PostAsJsonAsync(
         CarsUrl, NewCar(personId) with { Model = model }, _ct
      );
      response.EnsureSuccessStatusCode();
      return (await response.Content.ReadFromJsonAsync<CarDto>(_ct))!;
   }

   private static CarDto NewCar(Guid personId) => new(
      Guid.NewGuid(), "Volkswagen", "Golf", 42_500, [], personId
   );
}
