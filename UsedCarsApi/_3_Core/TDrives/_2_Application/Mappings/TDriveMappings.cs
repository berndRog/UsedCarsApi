using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;
using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;

namespace UsedCarsApi._3_Core.TDrives._2_Application.Mappings;

public static class TDriveMappings {
   public static TDriveDto ToTDriveDto(this TDrive tDrive) =>
      new(
         tDrive.Id,
         tDrive.PersonId,
         tDrive.CarId,
         tDrive.Start,
         tDrive.IsCompleted
      );
}
