using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.People._1_Ports;
using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;
using UsedCarsApi._3_Core.TDrives._2_Application.Mappings;
using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;
using UsedCarsApi._3_Core.TDrives._3_Domain.Errors;

namespace UsedCarsApi._3_Core.TDrives._2_Application.UseCases;

public sealed class TDriveUseCases(
   ITDriveRepository repository,
   IPersonRepository personRepository,
   ICarRepository carRepository,
   IUnitOfWork unitOfWork,
   IClock clock
) : ITDriveUseCases {
   public async Task<Result<TDriveDto>> CreateAsync(
      TDriveDto dto,
      CancellationToken ct
   ) {
      var id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id;
      var validation = await ValidateReferencesAsync(dto, id, null, ct);
      if (validation is not null)
         return Result<TDriveDto>.Failure(validation);

      var resultTDrive = TDrive.Create(
         id, dto.PersonId, dto.CarId, dto.Start, dto.IsCompleted, clock.UtcNow
      );
      if (resultTDrive.IsFailure)
         return Result<TDriveDto>.Failure(resultTDrive.Error);

      repository.Add(resultTDrive.Value);
      await unitOfWork.SaveAllChangesAsync(nameof(CreateAsync), ct);
      return Result<TDriveDto>.Success(resultTDrive.Value.ToTDriveDto());
   }

   public async Task<Result<TDriveDto>> UpdateAsync(
      Guid id,
      TDriveDto dto,
      CancellationToken ct
   ) {
      var tDrive = await repository.FindByIdAsync(id, ct);
      if (tDrive is null)
         return Result<TDriveDto>.Failure(TDriveErrors.TDriveNotFound);

      var validation = await ValidateReferencesAsync(dto, id, id, ct);
      if (validation is not null)
         return Result<TDriveDto>.Failure(validation);

      var updateResult = tDrive.Update(
         dto.PersonId, dto.CarId, dto.Start, dto.IsCompleted, clock.UtcNow
      );
      if (updateResult.IsFailure)
         return Result<TDriveDto>.Failure(updateResult.Error);

      await unitOfWork.SaveAllChangesAsync(nameof(UpdateAsync), ct);
      return Result<TDriveDto>.Success(tDrive.ToTDriveDto());
   }

   public async Task<Result> DeleteAsync(Guid id, CancellationToken ct) {
      var tDrive = await repository.FindByIdAsync(id, ct);
      if (tDrive is null)
         return Result.Failure(TDriveErrors.TDriveNotFound);

      repository.Remove(tDrive);
      await unitOfWork.SaveAllChangesAsync(nameof(DeleteAsync), ct);
      return Result.Success();
   }

   private async Task<UsedCarsApi._2_BuildingBlocks._3_Domain.Errors.DomainError?>
      ValidateReferencesAsync(
         TDriveDto dto,
         Guid id,
         Guid? exceptId,
         CancellationToken ct
      ) {
      if (await repository.ExistsByIdAsync(id, ct) && exceptId is null)
         return TDriveErrors.IdAlreadyExists;
      if (dto.PersonId == Guid.Empty)
         return TDriveErrors.PersonRequired;
      if (dto.CarId == Guid.Empty)
         return TDriveErrors.CarRequired;
      if (dto.Start == default)
         return TDriveErrors.StartRequired;
      if (dto.Start.Kind != DateTimeKind.Utc)
         return TDriveErrors.StartMustBeUtc;
      if (!await personRepository.ExistsByIdAsync(dto.PersonId, ct))
         return TDriveErrors.PersonNotFound;
      if (!await carRepository.ExistsByIdAsync(dto.CarId, ct))
         return TDriveErrors.CarNotFound;
      if (await repository.ExistsDuplicateAsync(
             dto.PersonId, dto.CarId, dto.Start, exceptId, ct))
         return TDriveErrors.Duplicate;
      return null;
   }
}
