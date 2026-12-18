using System.Net;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using UsedCarsClient.Api.Clients;
using UsedCarsClient.Api.Dtos;
using UsedCarsClientTest.Fakes;

namespace UsedCarsClientTest.Api;

public sealed class TDriveClientT {
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

   private static TDriveClient Client(FakeHandler handler) =>
      new(handler.CreateClient(), FakeHandler.Json, NullLogger<TDriveClient>.Instance);

   [Fact]
   public async Task ListItems_sendsOneRequest() {
      var handler = new FakeHandler(_ => FakeHandler.Json200(
         """[{"id":"50df1fbc-c915-4ce4-8d3e-168fe3013e03","driverFullName":"Frieda Fischer","carDisplayName":"Fiat 500","start":"2026-08-04T12:00:00Z","isCompleted":false}]"""));

      var result = await Client(handler).GetListItemsAsync(_ct);

      var row = result.Value!.Single();
      row.Start.Should().Be(new DateTime(2026, 8, 4, 12, 0, 0, DateTimeKind.Utc));
      row.Start.Kind.Should().Be(DateTimeKind.Utc);
      handler.Requests.Should().ContainSingle()
         .Which.RequestUri!.AbsolutePath.Should().Be("/usedcarsapi/v1/tdrives/list-items");
   }

   [Fact]
   public async Task Create_sendsStartAsUtcWithZ() {
      string? body = null;
      var handler = new FakeHandler(request => {
         body = request.Content!.ReadAsStringAsync().Result;
         return FakeHandler.Text(HttpStatusCode.Created, body, "application/json");
      });
      var dto = new TDriveDto(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
         new DateTime(2026, 10, 20, 15, 0, 0, DateTimeKind.Utc), false);

      var result = await Client(handler).CreateAsync(dto, _ct);

      result.IsSuccess.Should().BeTrue();
      body.Should().Contain("\"start\":\"2026-10-20T15:00:00Z\"");
   }
}
