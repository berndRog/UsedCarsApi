using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.Cars._2_Application.Mappings;
using UsedCarsApi._3_Core.Cars._3_Domain.Errors;
using UsedCarsApi._3_Core.Images._1_Ports;
using UsedCarsApi._3_Core.Images._2_Application.Dtos;
using UsedCarsApi._3_Core.Images._2_Application.Utils;

namespace UsedCarsApi._3_Core.Cars._2_Application.UseCases;

public sealed class CarImageUseCases(
   ICarRepository repository,
   IImageUseCases imageUseCases,
   IUnitOfWork unitOfWork,
   IClock clock,
   ILogger<CarImageUseCases> logger
) : ICarImageUseCases {
   public async Task<Result<CarDto>> UploadAsync(
      Guid carId,
      ImageUpload upload,
      string imageBaseUrl,
      CancellationToken ct
   ) {
      var car = await repository.FindByIdAsync(carId, ct);
      if (car is null)
         return Result<CarDto>.Failure(CarErrors.CarNotFound);

      var imageResult = await imageUseCases.CreateAsync(upload, ct);
      if (imageResult.IsFailure)
         return Result<CarDto>.Failure(imageResult.Error);

      var fileName = imageResult.Value.FileName;
      var imageUrl = ImageReference.BuildUrl(imageBaseUrl, fileName);
      var addResult = car.AddImage(imageUrl, clock.UtcNow);
      if (addResult.IsFailure) {
         await DeleteQuietlyAsync(fileName);
         return Result<CarDto>.Failure(addResult.Error);
      }

      try {
         await unitOfWork.SaveAllChangesAsync(nameof(UploadAsync), ct);
      }
      catch {
         await DeleteQuietlyAsync(fileName);
         throw;
      }

      return Result<CarDto>.Success(car.ToCarDto());
   }

   public async Task<Result<CarDto>> DeleteAsync(
      Guid carId,
      string fileName,
      string imageBaseUrl,
      CancellationToken ct
   ) {
      var car = await repository.FindByIdAsync(carId, ct);
      if (car is null)
         return Result<CarDto>.Failure(CarErrors.CarNotFound);

      var image = car.Images.SingleOrDefault(item =>
         ImageReference.TryGetManagedFileName(item.ImageUrl, imageBaseUrl, out var managedName) &&
         string.Equals(managedName, fileName, StringComparison.Ordinal)
      );
      if (image is null)
         return Result<CarDto>.Failure(CarErrors.ImageNotFound);

      var removeResult = car.RemoveImage(image.Id, clock.UtcNow);
      if (removeResult.IsFailure)
         return Result<CarDto>.Failure(removeResult.Error);

      await unitOfWork.SaveAllChangesAsync(nameof(DeleteAsync), ct);
      await DeleteQuietlyAsync(fileName);
      return Result<CarDto>.Success(car.ToCarDto());
   }

   private async Task DeleteQuietlyAsync(string fileName) {
      var result = await imageUseCases.DeleteAsync(fileName, CancellationToken.None);
      if (result.IsFailure)
         logger.LogWarning("Could not clean up car image {FileName}", fileName);
   }
}
