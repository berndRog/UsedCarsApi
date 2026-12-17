using System.Net;
using System.Net.Http.Json;
using System.Text;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.People._2_Application.Dtos;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;
using UsedCarsApi._4_Infrastructure.Persistence.Database;
using UsedCarsApiTest.TestInfrastructure;

namespace UsedCarsApiTest._5_ApiTests;

public sealed class CarsControllerE2eT : TestBaseEndToEnd {
   private const string PeopleUrl = "/usedcarsapi/v1/people";
   private const string CarsUrl = "/usedcarsapi/v1/cars";
   private const string TDrivesUrl = "/usedcarsapi/v1/tdrives";
   private const string ListItemsUrl = CarsUrl + "/list-items";
   private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

   [Fact]
   public async Task CreateAsync_validSeller_createsCarWithoutImages() {
      var person = await CreatePersonAsync();

      var response = await Client.PostAsJsonAsync(CarsUrl, NewCar(person.Id), _ct);
      var actual = await response.Content.ReadFromJsonAsync<CarDto>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.Created);
      actual.Should().NotBeNull();
      actual!.PersonId.Should().Be(person.Id);
      actual.ImageUrls.Should().BeEmpty();
   }

   [Fact]
   public async Task CreateAsync_threeImages_storesOrderAndRelativePaths() {
      var person = await CreatePersonAsync();
      string[] urls = [
         await UploadImageAsync(), await UploadImageAsync(), await UploadImageAsync()
      ];

      var created = await CreateCarAsync(person.Id, "Golf", urls);

      created.ImageUrls.Should().Equal(urls);
      var stored = await StoredImagesAsync(created.Id);
      stored.Should().Equal(
         (new Uri(urls[0]).AbsolutePath, 0),
         (new Uri(urls[1]).AbsolutePath, 1),
         (new Uri(urls[2]).AbsolutePath, 2)
      );
      stored.Should().OnlyContain(image => image.Path.StartsWith(ImagesUrl + "/"));
   }

   [Fact]
   public async Task UpdateAsync_swappedOrder_storesNewOrder() {
      var person = await CreatePersonAsync();
      var first = await UploadImageAsync();
      var second = await UploadImageAsync();
      var created = await CreateCarAsync(person.Id, "Golf", [first, second]);

      var updated = await UpdateCarAsync(created with { ImageUrls = [second, first] });

      updated.ImageUrls.Should().Equal(second, first);
      (await StoredImagesAsync(created.Id)).Should().Equal(
         (new Uri(second).AbsolutePath, 0),
         (new Uri(first).AbsolutePath, 1)
      );
   }

   [Fact]
   public async Task UpdateAsync_keepRemoveAdd_keepsAllFiles() {
      var person = await CreatePersonAsync();
      var kept = await UploadImageAsync();
      var removed = await UploadImageAsync();
      var created = await CreateCarAsync(person.Id, "Golf", [kept, removed]);
      var added = await UploadImageAsync();

      var updated = await UpdateCarAsync(created with { ImageUrls = [kept, added] });

      updated.ImageUrls.Should().Equal(kept, added);
      new[] { kept, removed, added }
         .Should().OnlyContain(url => File.Exists(ImageFilePath(url)));
   }

   [Fact]
   public async Task UpdateAsync_omittedImageUrls_removesAllReferences() {
      var person = await CreatePersonAsync();
      var url = await UploadImageAsync();
      var created = await CreateCarAsync(person.Id, "Golf", [url]);
      using var content = new StringContent(
         $$"""
         {"id":"{{created.Id}}","manufacturer":"Volkswagen","model":"Polo","price":19900,"personId":"{{person.Id}}"}
         """,
         Encoding.UTF8,
         "application/json"
      );

      var response = await Client.PutAsync($"{CarsUrl}/{created.Id}", content, _ct);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      var updated = await response.Content.ReadFromJsonAsync<CarDto>(_ct);
      updated!.Model.Should().Be("Polo");
      updated.ImageUrls.Should().BeEmpty();
      (await StoredImagesAsync(created.Id)).Should().BeEmpty();
      File.Exists(ImageFilePath(url)).Should().BeTrue();
   }

   [Theory]
   [InlineData("content://media/external/images/media/42")]
   [InlineData("https://example.org/car.jpg")]
   [InlineData("http://localhost" + ImagesUrl + "/00000000000000000000000000000000.png")]
   [InlineData("")]
   public async Task InvalidImageUrl_amongSeveral_rejectsPostAndPutWithoutChangingCar(string invalid) {
      var person = await CreatePersonAsync();
      var first = await UploadImageAsync();
      var second = await UploadImageAsync();
      var created = await CreateCarAsync(person.Id, "Golf", [first]);

      var post = await Client.PostAsJsonAsync(
         CarsUrl, NewCar(person.Id) with { ImageUrls = [first, invalid, second] }, _ct
      );
      var put = await Client.PutAsJsonAsync(
         $"{CarsUrl}/{created.Id}",
         created with { Model = "Polo", ImageUrls = [second, invalid, first] },
         _ct
      );

      foreach (var response in new[] { post, put }) {
         response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
         var problem = await ReadProblemAsync(response);
         problem.GetProperty("code").GetString().Should().Be("car.image_url_invalid");
      }
      var storedCars = await Client.GetFromJsonAsync<List<CarDto>>(CarsUrl, _ct);
      storedCars.Should().ContainSingle().Which.Should().BeEquivalentTo(created);
   }

   [Fact]
   public async Task PersonRelations_returnAbsoluteImageUrlsOfCurrentHost() {
      var person = await CreatePersonAsync();
      var url = await UploadImageAsync();
      var car = await CreateCarAsync(person.Id, "Golf", [url]);
      var drive = new TDriveDto(
         Guid.NewGuid(), person.Id, car.Id,
         new DateTime(2026, 10, 20, 15, 0, 0, DateTimeKind.Utc), false
      );
      (await Client.PostAsJsonAsync(TDrivesUrl, drive, _ct)).EnsureSuccessStatusCode();
      using var lanClient = Factory.CreateClient(new() {
         BaseAddress = new Uri("https://192.168.1.55:5082")
      });
      var expected = $"https://192.168.1.55:5082{new Uri(url).AbsolutePath}";

      var offered = await lanClient.GetFromJsonAsync<List<CarDto>>(
         $"{PeopleUrl}/{person.Id}/cars", _ct
      );
      var driven = await lanClient.GetFromJsonAsync<List<CarDto>>(
         $"{PeopleUrl}/{person.Id}/test-drive-cars", _ct
      );

      offered.Should().ContainSingle().Which.ImageUrls.Should().Equal(expected);
      driven.Should().ContainSingle().Which.ImageUrls.Should().Equal(expected);
   }

   [Fact]
   public async Task DeleteAsync_removesCarAndKeepsImageFiles() {
      var person = await CreatePersonAsync();
      var url = await UploadImageAsync();
      var car = await CreateCarAsync(person.Id, "Golf", [url]);

      var response = await Client.DeleteAsync($"{CarsUrl}/{car.Id}", _ct);

      response.StatusCode.Should().Be(HttpStatusCode.NoContent);
      File.Exists(ImageFilePath(url)).Should().BeTrue();
   }

   [Fact]
   public async Task GetListItemsAsync_emptyDatabase_returnsEmptyList() {
      var items = await Client.GetFromJsonAsync<List<CarListItemDto>>(ListItemsUrl, _ct);

      items.Should().BeEmpty();
   }

   [Fact]
   public async Task GetListItemsAsync_returnsSellerNameSortedByManufacturerAndModel() {
      var ada = await CreatePersonAsync();
      var grace = await CreatePersonAsync("Grace", "Hopper");
      var passat = await CreateCarAsync(ada.Id, "Passat");
      var golf = await CreateCarAsync(ada.Id, "Golf");
      var opel = await CreateCarAsync(grace.Id, "Mokka", manufacturer: "Opel");

      var items = await Client.GetFromJsonAsync<List<CarListItemDto>>(ListItemsUrl, _ct);

      items.Should().Equal(
         new CarListItemDto(opel.Id, "Opel Mokka", null, 42_500, "Grace Hopper"),
         new CarListItemDto(golf.Id, "Volkswagen Golf", null, 42_500, "Ada Lovelace"),
         new CarListItemDto(passat.Id, "Volkswagen Passat", null, 42_500, "Ada Lovelace")
      );
   }

   [Fact]
   public async Task GetListItemsAsync_primaryImageFollowsChangedOrder() {
      var person = await CreatePersonAsync();
      var first = await UploadImageAsync();
      var second = await UploadImageAsync();
      var car = await CreateCarAsync(person.Id, "Golf", [first, second]);

      var before = await Client.GetFromJsonAsync<List<CarListItemDto>>(ListItemsUrl, _ct);
      await UpdateCarAsync(car with { ImageUrls = [second, first] });
      var after = await Client.GetFromJsonAsync<List<CarListItemDto>>(ListItemsUrl, _ct);

      before.Should().ContainSingle().Which.PrimaryImageUrl.Should().Be(first);
      after.Should().ContainSingle().Which.PrimaryImageUrl.Should().Be(second);
   }

   [Fact]
   public async Task GetListItemsAsync_imageUrlUsesCurrentRequestHost() {
      var person = await CreatePersonAsync();
      var url = await UploadImageAsync();
      await CreateCarAsync(person.Id, "Golf", [url]);
      using var lanClient = Factory.CreateClient(new() {
         BaseAddress = new Uri("https://192.168.1.55:5082")
      });

      var items = await lanClient.GetFromJsonAsync<List<CarListItemDto>>(ListItemsUrl, _ct);

      items.Should().ContainSingle().Which.PrimaryImageUrl
         .Should().Be($"https://192.168.1.55:5082{new Uri(url).AbsolutePath}");
   }

   [Fact]
   public async Task CreateAsync_emptyManufacturer_returnsDomainCode() {
      var person = await CreatePersonAsync();

      var response = await Client.PostAsJsonAsync(
         CarsUrl, NewCar(person.Id) with { Manufacturer = "" }, _ct
      );

      response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
      var problem = await ReadProblemAsync(response);
      problem.GetProperty("code").GetString().Should().Be("car.manufacturer_required");
   }

   [Fact]
   public async Task CreateAsync_unknownSeller_returnsBadRequest() {
      var response = await Client.PostAsJsonAsync(
         CarsUrl, NewCar(Guid.NewGuid()), _ct
      );

      response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
   }

   [Fact]
   public async Task GetCarsAsync_returnsOneToManyRelationship() {
      var seller = await CreatePersonAsync();
      var otherSeller = await CreatePersonAsync("Grace", "Hopper");
      var first = await CreateCarAsync(seller.Id, "Golf");
      var second = await CreateCarAsync(seller.Id, "Passat");
      await CreateCarAsync(otherSeller.Id, "Mokka");

      var response = await Client.GetAsync(
         $"{PeopleUrl}/{seller.Id}/cars", _ct
      );
      var cars = await response.Content.ReadFromJsonAsync<List<CarDto>>(_ct);

      response.StatusCode.Should().Be(HttpStatusCode.OK);
      cars!.Select(car => car.Id).Should().BeEquivalentTo([first.Id, second.Id]);
   }

   [Fact]
   public async Task DeletePersonAsync_withOfferedCar_returnsConflict() {
      var seller = await CreatePersonAsync();
      await CreateCarAsync(seller.Id, "Golf");

      var response = await Client.DeleteAsync($"{PeopleUrl}/{seller.Id}", _ct);

      response.StatusCode.Should().Be(HttpStatusCode.Conflict);
   }

   private async Task<PersonDto> CreatePersonAsync(
      string firstName = "Ada",
      string lastName = "Lovelace"
   ) {
      var request = new PersonDto(
         Guid.NewGuid(), firstName, lastName, null, null, null
      );
      var response = await Client.PostAsJsonAsync(PeopleUrl, request, _ct);
      response.EnsureSuccessStatusCode();
      return (await response.Content.ReadFromJsonAsync<PersonDto>(_ct))!;
   }

   private async Task<CarDto> CreateCarAsync(
      Guid personId,
      string model,
      IReadOnlyList<string>? imageUrls = null,
      string manufacturer = "Volkswagen"
   ) {
      var request = NewCar(personId) with {
         Manufacturer = manufacturer, Model = model, ImageUrls = imageUrls ?? []
      };
      var response = await Client.PostAsJsonAsync(CarsUrl, request, _ct);
      response.StatusCode.Should().Be(HttpStatusCode.Created);
      return (await response.Content.ReadFromJsonAsync<CarDto>(_ct))!;
   }

   private async Task<CarDto> UpdateCarAsync(CarDto car) {
      var response = await Client.PutAsJsonAsync($"{CarsUrl}/{car.Id}", car, _ct);
      response.StatusCode.Should().Be(HttpStatusCode.OK);
      return (await response.Content.ReadFromJsonAsync<CarDto>(_ct))!;
   }

   // Reads the stored paths and positions directly from the database.
   private async Task<List<(string Path, int Position)>> StoredImagesAsync(Guid carId) {
      using var scope = Factory.Services.CreateScope();
      var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
      var images = await dbContext.CarImages.AsNoTracking()
         .Where(image => image.CarId == carId)
         .OrderBy(image => image.Position)
         .ToListAsync(_ct);
      return images.Select(image => (image.ImageUrl, image.Position)).ToList();
   }

   private static CarDto NewCar(Guid personId) => new(
      Guid.NewGuid(), "Volkswagen", "Golf", 42_500, [], personId
   );
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Der Client lädt Bilder zuerst hoch und speichert dann ihre URLs mit dem Auto.
 * - Die Tests prüfen Reihenfolge und relative Pfade direkt in der Datenbank.
 * - PUT ersetzt die Bildliste vollständig. Bilddateien bleiben liegen.
 * - Eine einzige ungültige URL lässt den ganzen Datensatz unverändert.
 * - Auch die Beziehungsabfragen unter /people/{id} liefern absolute URLs.
 * - /cars/list-items liefert Verkäufer und Hauptbild fertig für die Liste.
 */
