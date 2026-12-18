namespace UsedCarsClient.Api.Dtos;

// One finished row of the test drive list. Start is UTC.
public sealed record TDriveListItemDto(
   Guid Id,
   string DriverFullName,
   string CarDisplayName,
   DateTime Start,
   bool IsCompleted
);
