using System.Net;
using System.Net.Http.Json;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.People._2_Application.Dtos;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;
using UsedCarsApi._4_Infrastructure.Persistence.Database;
using UsedCarsApiTest.TestInfrastructure;

namespace UsedCarsApiTest._5_ApiTests;

public sealed class TDrivesControllerE2eT : TestBaseEndToEnd {
   private const string PeopleUrl = "/usedcarsapi/v1/people";
   private const string CarsUrl = "/usedcarsapi/v1/cars";
   private const string TDrivesUrl = "/usedcarsapi/v1/tdrives";
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

   [Fact]
   public async Task CreateAsync_utcStart_persistsUtcDateTime() {
      var (person, car) = await CreateReferencesAsync();
      var request = NewTDrive(person.Id, car.Id);

      var response = await Client.PostAsJsonAsync(TDrivesUrl, request, _ct);
      var actual = await response.Content.ReadFromJsonAsync<TDriveDto>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.Created);
      actual!.Start.Kind.Should().Be(DateTimeKind.Utc);

      using var scope = Factory.Services.CreateScope();
      var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
      var persisted = await dbContext.TDrives.AsNoTracking()
         .SingleAsync(item => item.Id == actual.Id, _ct);
      persisted.Start.Kind.Should().Be(DateTimeKind.Utc);
   }

   [Fact]
   public async Task CreateAsync_startWithoutUtcKind_returnsBadRequest() {
      var (person, car) = await CreateReferencesAsync();
      var request = NewTDrive(person.Id, car.Id) with {
         Start = DateTime.SpecifyKind(
            new DateTime(2026, 10, 20, 12, 0, 0),
            DateTimeKind.Unspecified
         )
      };

      var response = await Client.PostAsJsonAsync(TDrivesUrl, request, _ct);

      response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
   }

   [Fact]
   public async Task GetTestDriveCarsAsync_returnsManyToManyRelationship() {
      var (person, car) = await CreateReferencesAsync();
      var driveResponse = await Client.PostAsJsonAsync(
         TDrivesUrl, NewTDrive(person.Id, car.Id), _ct
      );
      driveResponse.EnsureSuccessStatusCode();

      var response = await Client.GetAsync(
         $"{PeopleUrl}/{person.Id}/test-drive-cars", _ct
      );
      var cars = await response.Content.ReadFromJsonAsync<List<CarDto>>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      cars!.Select(item => item.Id).Should().Equal(car.Id);
   }

   [Fact]
   public async Task DeleteCarAsync_withTestDrive_returnsConflict() {
      var (person, car) = await CreateReferencesAsync();
      var driveResponse = await Client.PostAsJsonAsync(
         TDrivesUrl, NewTDrive(person.Id, car.Id), _ct
      );
      driveResponse.EnsureSuccessStatusCode();

      var response = await Client.DeleteAsync($"{CarsUrl}/{car.Id}", _ct);

      response.StatusCode.Should().Be(HttpStatusCode.Conflict);
   }

   private async Task<(PersonDto Person, CarDto Car)> CreateReferencesAsync() {
      var personRequest = new PersonDto(
         Guid.NewGuid(), "Ada", "Lovelace", null, null, null
      );
      var personResponse = await Client.PostAsJsonAsync(PeopleUrl, personRequest, _ct);
      var person = (await personResponse.Content.ReadFromJsonAsync<PersonDto>(_ct))!;

      var carRequest = new CarDto(
         Guid.NewGuid(), "Volkswagen", "Golf", 42_500, [], person.Id
      );
      var carResponse = await Client.PostAsJsonAsync(CarsUrl, carRequest, _ct);
      var car = (await carResponse.Content.ReadFromJsonAsync<CarDto>(_ct))!;
      return (person, car);
   }

   private static TDriveDto NewTDrive(Guid personId, Guid carId) => new(
      Guid.NewGuid(),
      personId,
      carId,
      new DateTime(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc),
      false
   );
}
