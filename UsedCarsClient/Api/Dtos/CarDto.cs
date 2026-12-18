namespace UsedCarsClient.Api.Dtos;

// The first image is the main image.
public sealed record CarDto(
   Guid Id,
   string Manufacturer,
   string Model,
   int? Price,
   IReadOnlyList<string>? ImageUrls,
   Guid PersonId
);
