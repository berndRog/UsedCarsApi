using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Entities;
using UsedCarsApi._3_Core.TDrives._3_Domain.Errors;

namespace UsedCarsApi._3_Core.TDrives._3_Domain.Entities;

// TDrive resolves the many-to-many relationship Person <-> Car into two 1:n relationships.
public sealed class TDrive : AggregateRoot {
   public Guid PersonId { get; private set; }
   public Guid CarId { get; private set; }
   public DateTime Start { get; private set; }
   public bool IsCompleted { get; private set; }

   private TDrive() {
   }

   private TDrive(
      Guid id,
      Guid personId,
      Guid carId,
      DateTime start,
      bool isCompleted
   ) {
      Id = id;
      PersonId = personId;
      CarId = carId;
      Start = start;
      IsCompleted = isCompleted;
   }

   public static Result<TDrive> Create(
      Guid id,
      Guid personId,
      Guid carId,
      DateTime start,
      bool isCompleted,
      DateTime createdAt
   ) {
      var validation = Validate(personId, carId, start);
      if (validation.IsFailure)
         return Result<TDrive>.Failure(validation.Error);

      var tDrive = new TDrive(id, personId, carId, start, isCompleted);
      tDrive.Initialize(createdAt);
      return Result<TDrive>.Success(tDrive);
   }

   public Result Update(
      Guid personId,
      Guid carId,
      DateTime start,
      bool isCompleted,
      DateTime updatedAt
   ) {
      var validation = Validate(personId, carId, start);
      if (validation.IsFailure)
         return validation;

      PersonId = personId;
      CarId = carId;
      Start = start;
      IsCompleted = isCompleted;
      Touch(updatedAt);
      return Result.Success();
   }

   private static Result Validate(
      Guid personId,
      Guid carId,
      DateTime start
   ) {
      if (personId == Guid.Empty)
         return Result.Failure(TDriveErrors.PersonRequired);
      if (carId == Guid.Empty)
         return Result.Failure(TDriveErrors.CarRequired);
      if (start == default)
         return Result.Failure(TDriveErrors.StartRequired);
      if (start.Kind != DateTimeKind.Utc)
         return Result.Failure(TDriveErrors.StartMustBeUtc);
      return Result.Success();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - TDrive besitzt eigene fachliche Daten und ist deshalb mehr als eine reine Join-Tabelle.
 * - Start wird intern ausschließlich als DateTime mit DateTimeKind.Utc akzeptiert.
 * - Für die Android-UI erfolgt die Umrechnung zwischen Instant und LocalDateTime am Rand.
 */
