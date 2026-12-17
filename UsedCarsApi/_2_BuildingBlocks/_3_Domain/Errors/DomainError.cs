using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;

namespace UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;

// A domain/application error carries a stable code, readable message and
// a transport-neutral error category. Details carry extra values for clients,
// e.g. the next free start time.
public sealed record DomainError(
   string Code,
   string Message,
   WebErrorStatus Status,
   IReadOnlyDictionary<string, object?>? Details = null
) {
   // Success Results use one shared sentinel instead of null.
   public static readonly DomainError None =
      new(string.Empty, string.Empty, WebErrorStatus.None);
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Fehler werden als Werte modelliert und können durch mehrere Schichten laufen.
 * - Der Code ist für Clients stabiler als ein frei formulierter Meldungstext.
 * - Details sind optional. Sie liefern Werte, die ein Client auswerten kann,
 *   ohne den Meldungstext zu lesen.
 */
