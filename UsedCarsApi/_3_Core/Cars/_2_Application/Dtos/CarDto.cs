namespace UsedCarsApi._3_Core.Cars._2_Application.Dtos;

/// <summary>Car data in requests and responses.</summary>
/// <param name="Id" example="00000000-0100-0000-0000-000000000000">UUID of the car.</param>
/// <param name="Manufacturer" example="Volkswagen">Manufacturer, 1 to 50 characters.</param>
/// <param name="Model" example="Golf">Model, 1 to 50 characters.</param>
/// <param name="Price" example="42500">Optional. Must not be negative.</param>
/// <param name="ImageUrls">
/// Optional. URLs returned by POST /images in display order. A missing list
/// means no images. Responses always contain a list.
/// </param>
/// <param name="PersonId" example="01000000-0000-0000-0000-000000000000">UUID of the seller.</param>
public sealed record CarDto(
   Guid Id,
   string Manufacturer,
   string Model,
   int? Price,
   IReadOnlyList<string>? ImageUrls,
   Guid PersonId
);

/*
 * Lernziele und Didaktik
 * ----------------------
 * - ImageUrls enthält nur Text; Bilddaten gehören nicht zu diesem Vertrag.
 * - Die Liste ist nullable, weil der Android-Client eine leere Liste weglässt.
 *   Der Webclient sendet die Liste immer.
 * - Die XML-Kommentare beschreiben die JSON-Felder in Swagger.
 */
