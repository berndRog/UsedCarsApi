using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AwesomeAssertions;
using UsedCarsApi._1_Web.Dtos;

namespace UsedCarsApiTest.TestInfrastructure;

public abstract class TestBaseEndToEnd : IDisposable {
   protected UsedCarsApiFactory Factory { get; }
   protected HttpClient Client { get; }

   protected TestBaseEndToEnd() {
      // A fresh factory means a fresh SQLite database for every test instance.
      Factory = new UsedCarsApiFactory();

      // CreateClient starts the application lazily and routes HTTP calls through
      // ASP.NET Core TestServer instead of opening a real TCP port.
      Client = Factory.CreateClient();
   }

   protected const string ImagesUrl = "/usedcarsapi/v1/images";

   protected static readonly byte[] PngBytes = Convert.FromBase64String(
      "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAusB9WlH0wAAAABJRU5ErkJggg=="
   );

   protected static MultipartFormDataContent CreateMultipart(
      byte[] bytes,
      string fileName,
      string contentType
   ) {
      var form = new MultipartFormDataContent();
      var fileContent = new ByteArrayContent(bytes);
      fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
      form.Add(fileContent, "file", fileName);
      return form;
   }

   // Uploads a PNG through POST /images and returns its absolute URL.
   protected async Task<string> UploadImageAsync() {
      var ct = TestContext.Current.CancellationToken;
      using var content = CreateMultipart(PngBytes, "image.png", "image/png");
      var response = await Client.PostAsync(ImagesUrl, content, ct);
      response.StatusCode.Should().Be(HttpStatusCode.Created);
      var image = await response.Content.ReadFromJsonAsync<ImageUrlDto>(ct);
      return image!.ImageUrl;
   }

   protected string ImageFilePath(string imageUrl) =>
      Path.Combine(Factory.ImageDirectory, Path.GetFileName(new Uri(imageUrl).AbsolutePath));

   protected static async Task<JsonElement> ReadProblemAsync(HttpResponseMessage response) {
      var ct = TestContext.Current.CancellationToken;
      using var problem = await response.Content.ReadFromJsonAsync<JsonDocument>(ct);
      return problem!.RootElement.Clone();
   }

   public void Dispose() {
      // Dispose the client before the factory removes its temporary resources.
      Client.Dispose();
      Factory.Dispose();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Gemeinsamer Testaufbau wird einmal gekapselt und nicht in jedem Test kopiert.
 * - Die Tests kommunizieren über HttpClient mit der API und bleiben damit echte
 *   End-to-End-Tests der serverseitigen Schichten.
 */
