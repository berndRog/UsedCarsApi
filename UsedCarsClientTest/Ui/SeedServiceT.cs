using System.Net;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using UsedCarsClient.Api.Clients;
using UsedCarsClient.Core;
using UsedCarsClient.Seed;
using UsedCarsClientTest.Fakes;

namespace UsedCarsClientTest.Ui;

public sealed class SeedServiceT {
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

   // All four real clients share one fake server.
   private static SeedService Service(FakeHandler handler) {
      var json = FakeHandler.Json;
      return new SeedService(
         new PersonClient(handler.CreateClient(), json, NullLogger<PersonClient>.Instance),
         new CarClient(handler.CreateClient(), json, NullLogger<CarClient>.Instance),
         new TDriveClient(handler.CreateClient(), json, NullLogger<TDriveClient>.Instance),
         new ImageClient(handler.CreateClient(), json, NullLogger<ImageClient>.Instance)
      );
   }

   private static int _imageNumber;

   // Images get a new URL, data is echoed like the server does.
   private static HttpResponseMessage Created(HttpRequestMessage request) {
      var body = request.RequestUri!.AbsolutePath.EndsWith("/images")
         ? $$"""{"imageUrl":"http://localhost:5082/usedcarsapi/v1/images/{{Interlocked.Increment(ref _imageNumber)}}.png"}"""
         : request.Content!.ReadAsStringAsync().Result;
      return FakeHandler.Text(HttpStatusCode.Created, body, "application/json");
   }

   private static string Resource(HttpRequestMessage request) =>
      request.RequestUri!.AbsolutePath.Split('/').Last();

   [Fact]
   public async Task Seed_uploadsEachImageOnce_thenPeopleCarsTDrives() {
      var handler = new FakeHandler(Created);

      var result = await Service(handler).SeedAsync(_ct);

      result.IsSuccess.Should().BeTrue();
      handler.Requests.Should().OnlyContain(request => request.Method == HttpMethod.Post);
      // 26 people, 7 car photos and digit_2 to digit_8.
      var expected = Enumerable.Repeat("images", 40)
         .Concat(Enumerable.Repeat("people", 26))
         .Concat(Enumerable.Repeat("cars", 7))
         .Concat(Enumerable.Repeat("tdrives", 3));
      handler.Requests.Select(Resource).Should().Equal(expected);
   }

   [Fact]
   public async Task Seed_stopsAtFirstError() {
      var handler = new FakeHandler(request => Resource(request) == "people"
         ? FakeHandler.Problem(HttpStatusCode.BadRequest, """{"title":"Bad Request","code":"common.email_invalid"}""")
         : Created(request));

      var result = await Service(handler).SeedAsync(_ct);

      result.Error!.ErrorCode.Should().Be("common.email_invalid");
      handler.Requests.Should().HaveCount(41, "40 images, then the failing first person");
   }

   [Fact]
   public void SeedData_plannedDrivesInFuture_completedInPast() {
      var berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
      // 23:30 UTC is already 18.12. 00:30 in Berlin. The local day counts.
      var now = new DateTime(2026, 12, 17, 23, 30, 0, DateTimeKind.Utc);

      var drives = SeedData.TDrives(now, berlin);

      drives.Where(d => !d.IsCompleted).Should().HaveCount(2).And.OnlyContain(d => d.Start > now);
      drives.Where(d => d.IsCompleted).Should().ContainSingle().Which.Start.Should().BeBefore(now);
      drives.Select(d => LocalTime.Text(d.Start, berlin))
         .Should().Equal("19.12.2026 10:00", "20.12.2026 14:30", "17.12.2026 16:00");
   }

   [Fact]
   public void SeedData_hasTheSampleValues() {
      SeedData.People.Should().HaveCount(26);
      SeedData.Cars.Should().HaveCount(7);
      SeedData.People[6].Email.Should().Be("guenter.graf@freenet.de");
      SeedData.People[1].ImageUrl.Should().Be("woman_01.png");
      SeedData.Cars[4].ImageUrls.Should().HaveCount(8).And.EndWith("digit_8.png");
      foreach (var fileName in SeedData.People.Select(p => p.ImageUrl!)
                  .Concat(SeedData.Cars.SelectMany(c => c.ImageUrls!)))
         File.Exists(Path.Combine(SeedService.ImageDirectory, fileName)).Should().BeTrue(fileName);
   }
}
