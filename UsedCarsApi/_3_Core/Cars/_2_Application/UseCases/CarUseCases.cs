using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.Cars._2_Application.Mappings;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;
using UsedCarsApi._3_Core.Cars._3_Domain.Errors;
using UsedCarsApi._3_Core.Images._1_Ports;
using UsedCarsApi._3_Core.Images._2_Application.Utils;
using UsedCarsApi._3_Core.People._1_Ports;
using UsedCarsApi._3_Core.TDrives._1_Ports;

namespace UsedCarsApi._3_Core.Cars._2_Application.UseCases;

public sealed class CarUseCases(
   ICarRepository repository,
   IPersonRepository personRepository,
   ITDriveRepository tDriveRepository,
   IImageUseCases imageUseCases,
   IUnitOfWork unitOfWork,
   IClock clock,
   ILogger<CarUseCases> logger
) : ICarUseCases {
   public async Task<Result<CarDto>> CreateAsync(
      CarDto dto,
      CancellationToken ct
   ) {
      var id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id;
      if (await repository.ExistsByIdAsync(id, ct))
         return Result<CarDto>.Failure(CarErrors.IdAlreadyExists);
      if (dto.PersonId == Guid.Empty)
         return Result<CarDto>.Failure(CarErrors.SellerRequired);
      if (!await personRepository.ExistsByIdAsync(dto.PersonId, ct))
         return Result<CarDto>.Failure(CarErrors.SellerNotFound);

      var resultCar = Car.Create(
         id,
         dto.Manufacturer,
         dto.Model,
         dto.Price,
         dto.PersonId,
         clock.UtcNow
      );
      if (resultCar.IsFailure)
         return Result<CarDto>.Failure(resultCar.Error);

      repository.Add(resultCar.Value);
      await unitOfWork.SaveAllChangesAsync(nameof(CreateAsync), ct);
      return Result<CarDto>.Success(resultCar.Value.ToCarDto());
   }

   public async Task<Result<CarDto>> UpdateAsync(
      Guid id,
      CarDto dto,
      CancellationToken ct
   ) {
      var car = await repository.FindByIdAsync(id, ct);
      if (car is null)
         return Result<CarDto>.Failure(CarErrors.CarNotFound);
      if (dto.PersonId == Guid.Empty)
         return Result<CarDto>.Failure(CarErrors.SellerRequired);
      if (!await personRepository.ExistsByIdAsync(dto.PersonId, ct))
         return Result<CarDto>.Failure(CarErrors.SellerNotFound);

      var resultUpdate = car.Update(
         dto.Manufacturer,
         dto.Model,
         dto.Price,
         dto.PersonId,
         clock.UtcNow
      );
      if (resultUpdate.IsFailure)
         return Result<CarDto>.Failure(resultUpdate.Error);

      await unitOfWork.SaveAllChangesAsync(nameof(UpdateAsync), ct);
      return Result<CarDto>.Success(car.ToCarDto());
   }

   public async Task<Result> DeleteAsync(
      Guid id,
      string imageBaseUrl,
      CancellationToken ct
   ) {
      var car = await repository.FindByIdAsync(id, ct);
      if (car is null)
         return Result.Failure(CarErrors.CarNotFound);
      if (await tDriveRepository.ExistsByCarIdAsync(id, ct))
         return Result.Failure(CarErrors.HasTestDrives);

      var imageUrls = car.Images.Select(image => image.ImageUrl).ToList();
      repository.Remove(car);
      await unitOfWork.SaveAllChangesAsync(nameof(DeleteAsync), ct);

      foreach (var imageUrl in imageUrls) {
         if (!ImageReference.TryGetManagedFileName(imageUrl, imageBaseUrl, out var fileName))
            continue;
         var deleteResult = await imageUseCases.DeleteAsync(fileName, CancellationToken.None);
         if (deleteResult.IsFailure)
            logger.LogWarning("Could not delete car image {FileName}", fileName);
      }

      return Result.Success();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - JSON ändert Fahrzeugdaten, aber niemals die serververwaltete Bilderliste.
 * - Der Verkäufer muss existieren; vorhandene Testfahrten verhindern das Löschen.
 * - Bilddateien werden erst nach dem erfolgreichen Datenbank-Commit bereinigt.
 */
