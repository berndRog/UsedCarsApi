namespace UsedCarsApi._3_Core.Cars._2_Application.Dtos;

/// <summary>One row of the car list, ready for display.</summary>
/// <param name="Id" example="00000000-0100-0000-0000-000000000000">UUID of the car.</param>
/// <param name="DisplayName" example="Volkswagen Golf">Manufacturer and model.</param>
/// <param name="PrimaryImageUrl">
/// Absolute URL of the first image of the car, or null if the car has no image.
/// </param>
/// <param name="Price" example="42500">Optional price.</param>
/// <param name="SellerFullName" example="Ada Lovelace">First and last name of the seller.</param>
public sealed record CarListItemDto(
   Guid Id,
   string DisplayName,
   string? PrimaryImageUrl,
   int? Price,
   string? SellerFullName
);

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Die Zeile enthält fertige Texte für die Liste im Client.
 * - Den Namen des Verkäufers verbindet der Server mit einem JOIN. Der Client
 *   muss dafür keine weitere Anfrage senden.
 */
