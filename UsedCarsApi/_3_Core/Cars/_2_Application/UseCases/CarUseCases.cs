using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.Cars._2_Application.Mappings;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;
using UsedCarsApi._3_Core.Cars._3_Domain.Errors;
using UsedCarsApi._3_Core.Images._2_Application.Utils;
using UsedCarsApi._3_Core.People._1_Ports;
using UsedCarsApi._3_Core.TDrives._1_Ports;

namespace UsedCarsApi._3_Core.Cars._2_Application.UseCases;

public sealed class CarUseCases(
   ICarRepository repository,
   IPersonRepository personRepository,
   ITDriveRepository tDriveRepository,
   ImageReference imageReference,
   IUnitOfWork unitOfWork,
   IClock clock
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

      var imagePaths = imageReference.ResolveAll(dto.ImageUrls, CarErrors.ImageUrlInvalid);
      if (imagePaths.IsFailure)
         return Result<CarDto>.Failure(imagePaths.Error);

      var resultCar = Car.Create(
         id,
         dto.Manufacturer,
         dto.Model,
         dto.Price,
         dto.PersonId,
         imagePaths.Value,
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

      // Check all image URLs before the car changes.
      var imagePaths = imageReference.ResolveAll(dto.ImageUrls, CarErrors.ImageUrlInvalid);
      if (imagePaths.IsFailure)
         return Result<CarDto>.Failure(imagePaths.Error);

      var resultUpdate = car.Update(
         dto.Manufacturer,
         dto.Model,
         dto.Price,
         dto.PersonId,
         imagePaths.Value,
         clock.UtcNow
      );
      if (resultUpdate.IsFailure)
         return Result<CarDto>.Failure(resultUpdate.Error);

      await unitOfWork.SaveAllChangesAsync(nameof(UpdateAsync), ct);
      return Result<CarDto>.Success(car.ToCarDto());
   }

   public async Task<Result> DeleteAsync(
      Guid id,
      CancellationToken ct
   ) {
      var car = await repository.FindByIdAsync(id, ct);
      if (car is null)
         return Result.Failure(CarErrors.CarNotFound);
      if (await tDriveRepository.ExistsByCarIdAsync(id, ct))
         return Result.Failure(CarErrors.HasTestDrives);

      repository.Remove(car);
      await unitOfWork.SaveAllChangesAsync(nameof(DeleteAsync), ct);

      return Result.Success();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Erst POST /images, dann die Bild-URLs mit dem Auto speichern.
 * - Ist auch nur eine URL ungültig, bleibt das Auto unverändert.
 * - Der Verkäufer muss existieren; vorhandene Probefahrten verhindern das Löschen.
 * - Beim Löschen bleiben die Bilddateien liegen. So bleibt das Beispiel einfach.
 */
