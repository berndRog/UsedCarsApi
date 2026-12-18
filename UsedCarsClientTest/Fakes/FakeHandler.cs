using System.Net;
using System.Text;
using System.Text.Json;

namespace UsedCarsClientTest.Fakes;

// Replaces the server. Each test decides the answer.
public sealed class FakeHandler(
   Func<HttpRequestMessage, HttpResponseMessage> respond
) : HttpMessageHandler {
   public List<HttpRequestMessage> Requests { get; } = [];

   public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

   public HttpClient CreateClient() =>
      new(this) { BaseAddress = new Uri("http://localhost:5082/") };

   protected override Task<HttpResponseMessage> SendAsync(
      HttpRequestMessage request,
      CancellationToken ct
   ) {
      Requests.Add(request);
      return Task.FromResult(respond(request));
   }

   public static HttpResponseMessage Text(HttpStatusCode status, string body, string mediaType) =>
      new(status) { Content = new StringContent(body, Encoding.UTF8, mediaType) };

   public static HttpResponseMessage Json200(string body) =>
      Text(HttpStatusCode.OK, body, "application/json");

   public static HttpResponseMessage Problem(HttpStatusCode status, string body) =>
      Text(status, body, "application/problem+json");
}
