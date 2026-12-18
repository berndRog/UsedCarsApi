using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
   private const string ListItemsUrl = TDrivesUrl + "/list-items";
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

   // Table 5.1: one drive booked at 15:00.
   [Theory]
   [InlineData("14:29", null)]
   [InlineData("14:30", "15:31")]
   [InlineData("15:00", "15:31")]
   [InlineData("15:30", "15:31")]
   [InlineData("15:31", null)]
   public async Task CreateAsync_oneBooking_appliesGap(string start, string? freeFrom) {
      var (person, car) = await CreateReferencesAsync();
      await CreateTDriveAsync(person.Id, car.Id, At("15:00"));

      var response = await PostTDriveAsync(person.Id, car.Id, At(start));

      if (freeFrom is null)
         response.StatusCode.Should().Be(HttpStatusCode.Created);
      else
         await AssertCarBookedAsync(response, freeFrom);
   }

   [Fact]
   public async Task CreateAsync_twoBookingsInARow_returnsFreeFromAfterBoth() {
      var (person, car) = await CreateReferencesAsync();
      await CreateTDriveAsync(person.Id, car.Id, At("15:00"));
      await CreateTDriveAsync(person.Id, car.Id, At("15:31"));

      var response = await PostTDriveAsync(person.Id, car.Id, At("15:10"));

      await AssertCarBookedAsync(response, "16:02");
   }

   [Fact]
   public async Task CreateAsync_sameCarOtherPerson_returnsConflict() {
      var (person, car) = await CreateReferencesAsync();
      var other = await CreatePersonAsync("Grace", "Hopper");
      await CreateTDriveAsync(person.Id, car.Id, At("15:00"));

      var response = await PostTDriveAsync(other.Id, car.Id, At("15:10"));

      await AssertCarBookedAsync(response, "15:31");
   }

   [Fact]
   public async Task CreateAsync_otherCarSameTime_isAllowed() {
      var (person, car) = await CreateReferencesAsync();
      var otherCar = await CreateCarAsync(person.Id, "Opel", "Mokka");
      await CreateTDriveAsync(person.Id, car.Id, At("15:00"));

      var response = await PostTDriveAsync(person.Id, otherCar.Id, At("15:00"));

      response.StatusCode.Should().Be(HttpStatusCode.Created);
   }

   [Fact]
   public async Task CreateAsync_completedBooking_blocksAsWell() {
      var (person, car) = await CreateReferencesAsync();
      await CreateTDriveAsync(person.Id, car.Id, At("15:00"), isCompleted: true);

      var response = await PostTDriveAsync(person.Id, car.Id, At("15:20"));

      await AssertCarBookedAsync(response, "15:31");
   }

   [Fact]
   public async Task UpdateAsync_sameStart_isAllowed() {
      var (person, car) = await CreateReferencesAsync();
      var drive = await CreateTDriveAsync(person.Id, car.Id, At("15:00"));

      var response = await Client.PutAsJsonAsync(
         $"{TDrivesUrl}/{drive.Id}", drive with { IsCompleted = true }, _ct
      );
      var actual = await response.Content.ReadFromJsonAsync<TDriveDto>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      actual!.IsCompleted.Should().BeTrue();
   }

   [Fact]
   public async Task UpdateAsync_intoBookedTime_returnsConflictAndKeepsDrive() {
      var (person, car) = await CreateReferencesAsync();
      await CreateTDriveAsync(person.Id, car.Id, At("15:00"));
      var drive = await CreateTDriveAsync(person.Id, car.Id, At("17:00"));

      var response = await Client.PutAsJsonAsync(
         $"{TDrivesUrl}/{drive.Id}", drive with { Start = At("15:15") }, _ct
      );

      await AssertCarBookedAsync(response, "15:31");
      var stored = await Client.GetFromJsonAsync<TDriveDto>($"{TDrivesUrl}/{drive.Id}", _ct);
      stored.Should().Be(drive);
   }

   // The test clock stands at 08:00.
   [Theory]
   [InlineData("07:59")]
   [InlineData("08:00")]
   public async Task CreateAsync_plannedNotInFuture_returnsBadRequest(string start) {
      var (person, car) = await CreateReferencesAsync();

      var response = await PostTDriveAsync(person.Id, car.Id, At(start));

      await AssertStartInPastAsync(response);
      var count = await Client.GetFromJsonAsync<int>($"{TDrivesUrl}/count", _ct);
      count.Should().Be(0);
   }

   [Fact]
   public async Task CreateAsync_plannedOneMinuteAhead_isAllowed() {
      var (person, car) = await CreateReferencesAsync();

      var response = await PostTDriveAsync(person.Id, car.Id, At("08:01"));

      response.StatusCode.Should().Be(HttpStatusCode.Created);
   }

   [Fact]
   public async Task CreateAsync_completedYesterday_isAllowed() {
      var (person, car) = await CreateReferencesAsync();

      var response = await PostTDriveAsync(
         person.Id, car.Id, At("16:00").AddDays(-1), isCompleted: true
      );

      response.StatusCode.Should().Be(HttpStatusCode.Created);
   }

   [Fact]
   public async Task UpdateAsync_completePastDrive_isAllowed() {
      var (person, car) = await CreateReferencesAsync();
      var drive = await CreateTDriveAsync(person.Id, car.Id, At("15:00"));
      Factory.Clock.UtcNow = At("18:00");

      var response = await Client.PutAsJsonAsync(
         $"{TDrivesUrl}/{drive.Id}", drive with { IsCompleted = true }, _ct
      );
      var actual = await response.Content.ReadFromJsonAsync<TDriveDto>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      actual.Should().Be(drive with { IsCompleted = true });
   }

   [Fact]
   public async Task UpdateAsync_pastDriveToOtherPastStart_returnsBadRequestAndKeepsDrive() {
      var (person, car) = await CreateReferencesAsync();
      var drive = await CreateTDriveAsync(person.Id, car.Id, At("15:00"));
      Factory.Clock.UtcNow = At("18:00");

      var response = await Client.PutAsJsonAsync(
         $"{TDrivesUrl}/{drive.Id}", drive with { Start = At("16:00") }, _ct
      );

      await AssertStartInPastAsync(response);
      var stored = await Client.GetFromJsonAsync<TDriveDto>($"{TDrivesUrl}/{drive.Id}", _ct);
      stored.Should().Be(drive);
   }

   [Fact]
   public async Task GetListItemsAsync_emptyDatabase_returnsEmptyList() {
      var items = await Client.GetFromJsonAsync<List<TDriveListItemDto>>(ListItemsUrl, _ct);

      items.Should().BeEmpty();
   }

   [Fact]
   public async Task GetListItemsAsync_returnsNamesOpenFirstThenStart() {
      var (ada, golf) = await CreateReferencesAsync();
      var grace = await CreatePersonAsync("Grace", "Hopper");
      var mokka = await CreateCarAsync(grace.Id, "Opel", "Mokka");
      var done = await CreateTDriveAsync(ada.Id, golf.Id, At("09:00"), isCompleted: true);
      var late = await CreateTDriveAsync(ada.Id, golf.Id, At("17:00"));
      var early = await CreateTDriveAsync(grace.Id, mokka.Id, At("10:00"));

      var items = await Client.GetFromJsonAsync<List<TDriveListItemDto>>(ListItemsUrl, _ct);

      items.Should().Equal(
         new TDriveListItemDto(early.Id, "Grace Hopper", "Opel Mokka", At("10:00"), false),
         new TDriveListItemDto(late.Id, "Ada Lovelace", "Volkswagen Golf", At("17:00"), false),
         new TDriveListItemDto(done.Id, "Ada Lovelace", "Volkswagen Golf", At("09:00"), true)
      );
   }

   [Fact]
   public async Task GetListItemsAsync_startIsUtcWithZ() {
      var (person, car) = await CreateReferencesAsync();
      await CreateTDriveAsync(person.Id, car.Id, At("15:00"));

      using var json = await Client.GetFromJsonAsync<JsonDocument>(ListItemsUrl, _ct);

      json!.RootElement[0].GetProperty("start").GetString().Should().Be("2026-10-20T15:00:00Z");
   }

   private async Task<(PersonDto Person, CarDto Car)> CreateReferencesAsync() {
      var person = await CreatePersonAsync("Ada", "Lovelace");
      return (person, await CreateCarAsync(person.Id, "Volkswagen", "Golf"));
   }

   private async Task<PersonDto> CreatePersonAsync(string firstName, string lastName) {
      var request = new PersonDto(Guid.NewGuid(), firstName, lastName, null, null, null);
      var response = await Client.PostAsJsonAsync(PeopleUrl, request, _ct);
      response.EnsureSuccessStatusCode();
      return (await response.Content.ReadFromJsonAsync<PersonDto>(_ct))!;
   }

   private async Task<CarDto> CreateCarAsync(Guid personId, string manufacturer, string model) {
      var request = new CarDto(Guid.NewGuid(), manufacturer, model, 42_500, [], personId);
      var response = await Client.PostAsJsonAsync(CarsUrl, request, _ct);
      response.EnsureSuccessStatusCode();
      return (await response.Content.ReadFromJsonAsync<CarDto>(_ct))!;
   }

   private Task<HttpResponseMessage> PostTDriveAsync(
      Guid personId,
      Guid carId,
      DateTime start,
      bool isCompleted = false
   ) => Client.PostAsJsonAsync(
      TDrivesUrl, new TDriveDto(Guid.NewGuid(), personId, carId, start, isCompleted), _ct
   );

   private async Task<TDriveDto> CreateTDriveAsync(
      Guid personId,
      Guid carId,
      DateTime start,
      bool isCompleted = false
   ) {
      var response = await PostTDriveAsync(personId, carId, start, isCompleted);
      response.StatusCode.Should().Be(HttpStatusCode.Created);
      return (await response.Content.ReadFromJsonAsync<TDriveDto>(_ct))!;
   }

   // Checks the 409 body that the Android client evaluates.
   private static async Task AssertCarBookedAsync(HttpResponseMessage response, string freeFrom) {
      response.StatusCode.Should().Be(HttpStatusCode.Conflict);
      response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
      var problem = await ReadProblemAsync(response);
      problem.GetProperty("code").GetString().Should().Be("tdrive.car_booked");
      problem.GetProperty("detail").GetString()
         .Should().Be("The car is already booked at this time.");
      problem.GetProperty("freeFrom").GetString()
         .Should().Be($"2026-10-20T{freeFrom}:00Z");
   }

   private static async Task AssertStartInPastAsync(HttpResponseMessage response) {
      response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
      var problem = await ReadProblemAsync(response);
      problem.GetProperty("code").GetString().Should().Be("tdrive.start_in_past");
      problem.GetProperty("detail").GetString()
         .Should().Be("The start of a planned test drive must be in the future.");
   }

   // All times in the tests lie on 2026-10-20 in UTC.
   private static DateTime At(string time) =>
      DateTime.SpecifyKind(DateTime.Parse($"2026-10-20T{time}:00"), DateTimeKind.Utc);

   private static TDriveDto NewTDrive(Guid personId, Guid carId) => new(
      Guid.NewGuid(),
      personId,
      carId,
      new DateTime(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc),
      false
   );
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Die Tests folgen der Tabelle aus dem Auftrag: 30 Minuten Abstand pro Auto.
 * - Eine Ablehnung liefert 409 mit code und freeFrom in UTC.
 * - Eine geplante Probefahrt beginnt in der Zukunft, sonst 400. Die feste Uhr
 *   prüft die Grenze auf die Minute genau.
 * - Andere Autos stören nicht. Abgeschlossene Probefahrten zählen mit.
 * - Beim Ändern zählt die eigene Probefahrt nicht.
 * - /tdrives/list-items liefert die Namen von Fahrer und Auto in jeder Zeile.
 */
