using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AwesomeAssertions;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.People._2_Application.Dtos;
using UsedCarsApiTest.TestInfrastructure;

namespace UsedCarsApiTest._5_ApiTests;

public sealed class CarImagesControllerE2eT : TestBaseEndToEnd {
   private const string PeopleUrl = "/usedcarsapi/v1/people";
   private const string CarsUrl = "/usedcarsapi/v1/cars";
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;
   private static readonly byte[] PngBytes = Convert.FromBase64String(
      "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAusB9WlH0wAAAABJRU5ErkJggg=="
   );

   [Fact]
   public async Task UploadAsync_twice_appendsOrderedImageUrls() {
      var car = await CreateCarAsync();

      var first = await UploadAsync(car.Id);
      var second = await UploadAsync(car.Id);

      first.ImageUrls.Should().HaveCount(1);
      second.ImageUrls.Should().HaveCount(2);
      second.ImageUrls[0].Should().Be(first.ImageUrls[0]);
      second.ImageUrls[1].Should().NotBe(first.ImageUrls[0]);
      second.ImageUrls.All(url => File.Exists(FilePath(url))).Should().BeTrue();
   }

   [Fact]
   public async Task DeleteAsync_removesOnlySelectedImage() {
      var car = await CreateCarAsync();
      var first = await UploadAsync(car.Id);
      var second = await UploadAsync(car.Id);
      var firstUrl = first.ImageUrls.Single();
      var secondUrl = second.ImageUrls.Last();
      var firstFileName = Path.GetFileName(new Uri(firstUrl).AbsolutePath);

      var response = await Client.DeleteAsync(
         $"{CarsUrl}/{car.Id}/images/{firstFileName}", _ct
      );
      var actual = await response.Content.ReadFromJsonAsync<CarDto>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      actual!.ImageUrls.Should().Equal(secondUrl);
      File.Exists(FilePath(firstUrl)).Should().BeFalse();
      File.Exists(FilePath(secondUrl)).Should().BeTrue();
   }

   [Fact]
   public async Task DeleteCarAsync_removesAllImageFiles() {
      var car = await CreateCarAsync();
      var updated = await UploadAsync(car.Id);
      updated = await UploadAsync(car.Id);
      var files = updated.ImageUrls.Select(FilePath).ToList();

      var response = await Client.DeleteAsync($"{CarsUrl}/{car.Id}", _ct);

      response.StatusCode.Should().Be(HttpStatusCode.NoContent);
      files.All(file => !File.Exists(file)).Should().BeTrue();
   }

   private async Task<CarDto> CreateCarAsync() {
      var person = new PersonDto(
         Guid.NewGuid(), "Ada", "Lovelace", null, null, null
      );
      var personResponse = await Client.PostAsJsonAsync(PeopleUrl, person, _ct);
      personResponse.EnsureSuccessStatusCode();

      var car = new CarDto(
         Guid.NewGuid(), "Volkswagen", "Golf", 42_500, [], person.Id
      );
      var carResponse = await Client.PostAsJsonAsync(CarsUrl, car, _ct);
      carResponse.EnsureSuccessStatusCode();
      return (await carResponse.Content.ReadFromJsonAsync<CarDto>(_ct))!;
   }

   private async Task<CarDto> UploadAsync(Guid carId) {
      using var content = new MultipartFormDataContent();
      var file = new ByteArrayContent(PngBytes);
      file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
      content.Add(file, "file", "car.png");
      var response = await Client.PostAsync($"{CarsUrl}/{carId}/images", content, _ct);
      response.EnsureSuccessStatusCode();
      return (await response.Content.ReadFromJsonAsync<CarDto>(_ct))!;
   }

   private string FilePath(string imageUrl) => Path.Combine(
      Factory.ImageDirectory,
      Path.GetFileName(new Uri(imageUrl).AbsolutePath)
   );
}
