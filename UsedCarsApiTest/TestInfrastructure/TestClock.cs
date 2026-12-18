using UsedCarsApi._2_BuildingBlocks._1_Ports;

namespace UsedCarsApiTest.TestInfrastructure;

// Stands still until a test sets a new time.
public sealed class TestClock : IClock {
   public DateTime UtcNow { get; set; } =
      new(2026, 10, 20, 8, 0, 0, DateTimeKind.Utc);
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Die Test-Uhr ersetzt SystemClock. So hängt kein Test vom heutigen Datum ab.
 * - Ein Test kann die Uhr vorstellen. Dann liegt eine geplante Probefahrt in
 *   der Vergangenheit, ohne dass der Test warten muss.
 */
