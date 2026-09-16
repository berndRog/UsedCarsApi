namespace UsedCarsApi._3_Core.Cars._2_Application.Dtos;

// JSON DTO used for Car requests and responses.
public sealed record CarDto(
   Guid Id,
   string Manufacturer,
   string Model,
   int? Price,
   IReadOnlyList<string> ImageUrls,
   Guid PersonId
);
