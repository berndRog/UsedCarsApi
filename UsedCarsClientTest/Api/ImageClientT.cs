using System.Net;
using AwesomeAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using UsedCarsClient.Api.Clients;
using UsedCarsClientTest.Fakes;

namespace UsedCarsClientTest.Api;

public sealed class ImageClientT {
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

   private static ImageClient Client(FakeHandler handler) =>
      new(handler.CreateClient(), FakeHandler.Json, NullLogger<ImageClient>.Instance);

   [Fact]
   public async Task Upload_sendsOneFileField() {
      string? mediaType = null;
      string? body = null;
      // The content is disposed after sending, so the handler reads it at once.
      var handler = new FakeHandler(request => {
         mediaType = request.Content!.Headers.ContentType!.MediaType;
         body = request.Content.ReadAsStringAsync().Result;
         return FakeHandler.Text(HttpStatusCode.Created,
            """{"imageUrl":"http://localhost:5082/usedcarsapi/v1/images/abc.png"}""",
            "application/json");
      });
      using var stream = new MemoryStream([1, 2, 3]);

      var result = await Client(handler).UploadAsync(stream, "ada.png", "image/png", _ct);

      result.Value!.ImageUrl.Should().EndWith("/images/abc.png");
      handler.Requests.Single().RequestUri!.AbsolutePath.Should().Be("/usedcarsapi/v1/images");
      mediaType.Should().Be("multipart/form-data");
      body.Should().Contain("name=file").And.Contain("filename=ada.png");
      body.Should().Contain("Content-Type: image/png");
      body!.Split("Content-Disposition").Should().HaveCount(2, "exactly one field is sent");
   }

   [Fact]
   public async Task Upload_emptyContentType_sendsNothing() {
      var handler = new FakeHandler(_ => throw new InvalidOperationException("no request expected"));
      using var stream = new MemoryStream([1]);

      var result = await Client(handler).UploadAsync(stream, "ada", "", _ct);

      result.Error!.ErrorCode.Should().Be("image.type_unsupported");
      handler.Requests.Should().BeEmpty();
   }
}
