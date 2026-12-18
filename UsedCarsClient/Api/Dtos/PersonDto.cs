namespace UsedCarsClient.Api.Dtos;

// Same JSON fields as the server. ImageUrl is an absolute URL or null.
public sealed record PersonDto(
   Guid Id,
   string FirstName,
   string LastName,
   string? Email,
   string? Phone,
   string? ImageUrl
);
