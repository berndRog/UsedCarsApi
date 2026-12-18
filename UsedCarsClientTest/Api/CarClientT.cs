using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using UsedCarsClient.Api.Clients;
using UsedCarsClientTest.Fakes;

namespace UsedCarsClientTest.Api;

public sealed class CarClientT {
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

   [Fact]
   public async Task ListItems_sendsOneRequest() {
      var handler = new FakeHandler(_ => FakeHandler.Json200(
         """[{"id":"00000000-0100-0000-0000-000000000000","displayName":"Fiat 500","primaryImageUrl":null,"price":18900,"sellerFullName":"Arne Arndt"}]"""));
      var client = new CarClient(handler.CreateClient(), FakeHandler.Json, NullLogger<CarClient>.Instance);

      var result = await client.GetListItemsAsync(_ct);

      result.Value!.Single().SellerFullName.Should().Be("Arne Arndt");
      handler.Requests.Should().ContainSingle()
         .Which.RequestUri!.AbsolutePath.Should().Be("/usedcarsapi/v1/cars/list-items");
   }
}
