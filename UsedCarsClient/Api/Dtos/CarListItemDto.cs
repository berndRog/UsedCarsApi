namespace UsedCarsClient.Api.Dtos;

// One finished row of the car list. The server joins seller and main image.
public sealed record CarListItemDto(
   Guid Id,
   string DisplayName,
   string? PrimaryImageUrl,
   int? Price,
   string? SellerFullName
);
