namespace UsedCarsApi._3_Core.TDrives._2_Application.Dtos;

public sealed record TDriveDto(
   Guid Id,
   Guid PersonId,
   Guid CarId,
   DateTime Start,
   bool IsCompleted
);
