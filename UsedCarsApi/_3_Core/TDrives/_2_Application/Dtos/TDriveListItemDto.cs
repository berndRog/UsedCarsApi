namespace UsedCarsApi._3_Core.TDrives._2_Application.Dtos;

/// <summary>One row of the test drive list, ready for display.</summary>
/// <param name="Id" example="50df1fbc-c915-4ce4-8d3e-168fe3013e03">UUID of the test drive.</param>
/// <param name="DriverFullName" example="Ada Lovelace">First and last name of the driver.</param>
/// <param name="CarDisplayName" example="Volkswagen Golf">Manufacturer and model of the car.</param>
/// <param name="Start" example="2030-10-20T15:00:00Z">Start as a UTC timestamp with Z.</param>
/// <param name="IsCompleted" example="false">True if the test drive took place.</param>
public sealed record TDriveListItemDto(
   Guid Id,
   string DriverFullName,
   string CarDisplayName,
   DateTime Start,
   bool IsCompleted
);

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Die Zeile enthält die Namen von Fahrer und Auto aus zwei weiteren Tabellen.
 * - Der Server verbindet die Tabellen in einer Abfrage. Der Client zeigt
 *   die Zeile nur an.
 */
