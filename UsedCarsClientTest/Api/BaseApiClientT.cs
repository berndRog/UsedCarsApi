using System.Net;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using UsedCarsClient.Api.Clients;
using UsedCarsClientTest.Fakes;

namespace UsedCarsClientTest.Api;

// BaseApiClient is tested through PersonClient, the smallest real client.
public sealed class BaseApiClientT {
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

   private static readonly Guid AdaId = Guid.Parse("01000000-0000-0000-0000-000000000000");

   private static PersonClient Client(FakeHandler handler) =>
      new(handler.CreateClient(), FakeHandler.Json, NullLogger<PersonClient>.Instance);

   [Fact]
   public async Task Ok200_readsJson() {
      var handler = new FakeHandler(_ => FakeHandler.Json200(
         """{"id":"01000000-0000-0000-0000-000000000000","firstName":"Ada","lastName":"Lovelace","email":null,"phone":null,"imageUrl":null}"""));

      var result = await Client(handler).GetByIdAsync(AdaId, _ct);

      result.IsSuccess.Should().BeTrue();
      result.Value!.FirstName.Should().Be("Ada");
      handler.Requests.Single().RequestUri!.AbsolutePath
         .Should().Be("/usedcarsapi/v1/people/01000000-0000-0000-0000-000000000000");
   }

   [Fact]
   public async Task NoContent204_isSuccess() {
      var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.NoContent));

      var result = await Client(handler).DeleteAsync(AdaId, _ct);

      result.IsSuccess.Should().BeTrue();
      result.Value.Should().BeTrue();
      handler.Requests.Single().Method.Should().Be(HttpMethod.Delete);
   }

   [Fact]
   public async Task Conflict409_readsCodeAndFreeFrom() {
      var handler = new FakeHandler(_ => FakeHandler.Problem(HttpStatusCode.Conflict,
         """{"title":"Conflict","status":409,"detail":"The car is already booked at this time.","code":"tdrive.car_booked","freeFrom":"2026-10-20T15:31:00Z"}"""));

      var result = await Client(handler).GetByIdAsync(AdaId, _ct);

      result.IsFailure.Should().BeTrue();
      result.Error!.Status.Should().Be(409);
      result.Error.ErrorCode.Should().Be("tdrive.car_booked");
      result.Error.FreeFrom.Should().Be(new DateTime(2026, 10, 20, 15, 31, 0, DateTimeKind.Utc));
      result.Error.FreeFrom!.Value.Kind.Should().Be(DateTimeKind.Utc);
   }

   [Fact]
   public async Task BadRequest400_withoutCode() {
      var handler = new FakeHandler(_ => FakeHandler.Problem(HttpStatusCode.BadRequest,
         """{"title":"One or more validation errors occurred.","status":400,"errors":{"FirstName":["The FirstName field is required."]}}"""));

      var result = await Client(handler).GetByIdAsync(AdaId, _ct);

      result.Error!.Status.Should().Be(400);
      result.Error.ErrorCode.Should().BeNull();
      result.Error.FreeFrom.Should().BeNull();
   }

   [Fact]
   public async Task ResponseWithoutJson_isFailure() {
      var handler = new FakeHandler(_ =>
         FakeHandler.Text(HttpStatusCode.OK, "<html>Proxy</html>", "text/html"));

      var result = await Client(handler).GetByIdAsync(AdaId, _ct);

      result.IsFailure.Should().BeTrue();
      result.Error!.Status.Should().Be(200);
   }

   [Fact]
   public async Task ErrorWithoutJson_keepsStatus() {
      var handler = new FakeHandler(_ =>
         FakeHandler.Text(HttpStatusCode.BadGateway, "Bad Gateway", "text/plain"));

      var result = await Client(handler).GetByIdAsync(AdaId, _ct);

      result.Error!.Status.Should().Be(502);
      result.Error.ErrorCode.Should().BeNull();
   }

   [Fact]
   public async Task ServerNotReachable_isStatus0() {
      var handler = new FakeHandler(_ => throw new HttpRequestException("Connection refused"));

      var result = await Client(handler).GetAllAsync(_ct);

      result.IsFailure.Should().BeTrue();
      result.Error!.Status.Should().Be(0);
   }
}
