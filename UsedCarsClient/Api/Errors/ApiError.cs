namespace UsedCarsClient.Api.Errors;

// Status 0 means that no HTTP response arrived.
// FreeFrom is only set for tdrive.car_booked.
public sealed record ApiError(
   int Status,
   string Title,
   string? Detail = null,
   string? ErrorCode = null,
   DateTime? FreeFrom = null
);
