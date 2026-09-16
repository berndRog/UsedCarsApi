using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;

namespace UsedCarsApi._3_Core.TDrives._3_Domain.Errors;

public static class TDriveErrors {
   public static readonly DomainError IdAlreadyExists =
      new("tdrive.id_exists", "A test drive with this id already exists.", WebErrorStatus.Conflict);
   public static readonly DomainError TDriveNotFound =
      new("tdrive.not_found", "The test drive was not found.", WebErrorStatus.NotFound);
   public static readonly DomainError PersonRequired =
      new("tdrive.person_required", "A test drive requires a person.", WebErrorStatus.BadRequest);
   public static readonly DomainError PersonNotFound =
      new("tdrive.person_not_found", "The person was not found.", WebErrorStatus.BadRequest);
   public static readonly DomainError CarRequired =
      new("tdrive.car_required", "A test drive requires a car.", WebErrorStatus.BadRequest);
   public static readonly DomainError CarNotFound =
      new("tdrive.car_not_found", "The car was not found.", WebErrorStatus.BadRequest);
   public static readonly DomainError StartRequired =
      new("tdrive.start_required", "A start time is required.", WebErrorStatus.BadRequest);
   public static readonly DomainError StartMustBeUtc =
      new("tdrive.start_not_utc", "Start must be a UTC timestamp.", WebErrorStatus.BadRequest);
   public static readonly DomainError Duplicate =
      new("tdrive.duplicate", "The same test drive already exists.", WebErrorStatus.Conflict);
}
