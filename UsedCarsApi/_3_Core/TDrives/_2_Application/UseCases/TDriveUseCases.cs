using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;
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
      var validation = await ValidateAsync(dto, id, null, ct);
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

      var validation = await ValidateAsync(dto, id, tDrive, ct);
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

   // stored is the drive before the change, or null for a new drive.
   private async Task<DomainError?>
      ValidateAsync(
         TDriveDto dto,
         Guid id,
         TDrive? stored,
         CancellationToken ct
      ) {
      if (await repository.ExistsByIdAsync(id, ct) && stored is null)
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
      if (IsStartInPast(dto, stored))
         return TDriveErrors.StartInPast;
      return await CheckCarIsFreeAsync(id, dto.CarId, dto.Start, ct);
   }

   // Rule: a planned drive starts in the future. An unchanged start is not
   // checked again, so a past drive can still be completed.
   private bool IsStartInPast(TDriveDto dto, TDrive? stored) =>
      !dto.IsCompleted && dto.Start != stored?.Start && dto.Start <= clock.UtcNow;

   // Rule: the start times of two drives of the same car lie more than
   // 30 minutes apart. The own drive does not count when it is changed.
   // Completed drives count as well.
   private async Task<DomainError?>
      CheckCarIsFreeAsync(
         Guid id,
         Guid carId,
         DateTime start,
         CancellationToken ct
      ) {
      var drives = await repository.FindByCarIdAsync(carId, ct);

      // Sorting lets one pass skip several bookings in a row.
      var freeFrom = start;
      foreach (var drive in drives.Where(d => d.Id != id).OrderBy(d => d.Start)) {
         if ((drive.Start - freeFrom).Duration() <= MinGap)
            freeFrom = drive.Start + MinGap + TimeSpan.FromMinutes(1);
      }

      return freeFrom == start ? null : TDriveErrors.CarBooked(freeFrom);
   }

   private static readonly TimeSpan MinGap = TimeSpan.FromMinutes(30);
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Regeln, die mehrere Datensätze betreffen, prüft der Server in einem Use Case:
 *   lesen, Regel prüfen, erst dann schreiben.
 * - Beide Regeln gelten für Create und Update und stehen deshalb nur einmal im Code.
 * - Der Beginn einer geplanten Probefahrt liegt in der Zukunft. Beim Ändern gilt
 *   das nur für einen neuen Beginn. Sonst könnte man eine vergangene Fahrt nicht
 *   mehr abschließen.
 * - Die aktuelle Zeit kommt von IClock. So prüfen die Tests die Grenze genau.
 * - Ein eindeutiger Index erkennt nur gleiche Werte, keinen Abstand.
 * - Bei einer Ablehnung nennt der Server die nächste freie Startzeit in UTC.
 * - Bewusst in Kauf genommen: Zwei gleichzeitige Anfragen können beide vor dem
 *   Speichern prüfen und die Regel umgehen. Für das Lehrprojekt genügt das.
 */
