namespace UsedCarsClient.Api.Dtos;

// Start is UTC and is sent with Z.
public sealed record TDriveDto(
   Guid Id,
   Guid PersonId,
   Guid CarId,
   DateTime Start,
   bool IsCompleted
);
