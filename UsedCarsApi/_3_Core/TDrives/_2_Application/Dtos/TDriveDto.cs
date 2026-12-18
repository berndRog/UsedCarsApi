namespace UsedCarsApi._3_Core.TDrives._2_Application.Dtos;

/// <summary>Test drive data in requests and responses.</summary>
/// <param name="Id" example="50df1fbc-c915-4ce4-8d3e-168fe3013e03">UUID of the test drive.</param>
/// <param name="PersonId" example="01000000-0000-0000-0000-000000000000">UUID of the driver.</param>
/// <param name="CarId" example="00000000-0100-0000-0000-000000000000">UUID of the car.</param>
/// <param name="Start" example="2030-10-20T15:00:00Z">
/// Start as a UTC timestamp with Z. Two test drives of the same car start more
/// than 30 minutes apart. A new start of a planned test drive must be in the
/// future.
/// </param>
/// <param name="IsCompleted" example="false">
/// True if the test drive took place. A completed test drive still blocks the car.
/// </param>
public sealed record TDriveDto(
   Guid Id,
   Guid PersonId,
   Guid CarId,
   DateTime Start,
   bool IsCompleted
);

/*
 * Lernziele und Didaktik
 * ----------------------
 * - DTOs verhindern, dass die Domain-Entität direkt zum HTTP-Vertragsmodell wird.
 * - Start wird als UTC-Zeitpunkt mit Z übertragen.
 * - Die XML-Kommentare beschreiben die JSON-Felder in Swagger.
 */
