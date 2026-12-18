using UsedCarsClient.Api.Contracts;
using UsedCarsClient.Api.Errors;
using UsedCarsClient.Core;

namespace UsedCarsClient.Seed;

// Creates the sample data through the API, like a user would.
public sealed class SeedService(
   IPersonClient personClient,
   ICarClient carClient,
   ITDriveClient tDriveClient,
   IImageClient imageClient
) {
   public static readonly string ImageDirectory =
      Path.Combine(AppContext.BaseDirectory, "Seed", "Images");

   // Order: images, people, cars, test drives. The first error stops the run.
   // Data stored before stays on the server, there is no rollback.
   public async Task<Result<bool>> SeedAsync(CancellationToken ct = default) {
      // Each file is uploaded once. Several cars share the digit images.
      var fileNames = SeedData.People.Select(person => person.ImageUrl!)
         .Concat(SeedData.Cars.SelectMany(car => car.ImageUrls!))
         .Distinct()
         .ToList();

      var urls = new Dictionary<string, string>();
      foreach (var fileName in fileNames) {
         await using var stream = File.OpenRead(Path.Combine(ImageDirectory, fileName));
         var uploaded = await imageClient.UploadAsync(stream, fileName, "image/png", ct);
         if (uploaded.IsFailure)
            return Fail(uploaded.Error!);
         urls[fileName] = uploaded.Value!.ImageUrl;
      }

      foreach (var person in SeedData.People) {
         var result = await personClient.CreateAsync(
            person with { ImageUrl = urls[person.ImageUrl!] }, ct);
         if (result.IsFailure)
            return Fail(result.Error!);
      }

      foreach (var car in SeedData.Cars) {
         var result = await carClient.CreateAsync(
            car with { ImageUrls = [.. car.ImageUrls!.Select(fileName => urls[fileName])] }, ct);
         if (result.IsFailure)
            return Fail(result.Error!);
      }

      foreach (var tDrive in SeedData.TDrives(DateTime.UtcNow, TimeZoneInfo.Local)) {
         var result = await tDriveClient.CreateAsync(tDrive, ct);
         if (result.IsFailure)
            return Fail(result.Error!);
      }

      return Result<bool>.Success(true);
   }

   private static Result<bool> Fail(ApiError error) => Result<bool>.Failure(error);
}
