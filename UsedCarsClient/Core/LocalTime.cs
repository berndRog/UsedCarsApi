using System.Globalization;

namespace UsedCarsClient.Core;

// Converts between UTC (API) and local time (form and list).
// The zone is a parameter, so tests do not depend on the machine.
public static class LocalTime {
   public const string Format = "dd.MM.yyyy HH:mm";

   public static DateTime ToLocal(DateTime utc, TimeZoneInfo zone) =>
      TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone);

   // Null for a time that does not exist, e.g. 02:30 when summer time starts.
   // ConvertTimeToUtc would throw for it.
   public static DateTime? ToUtc(DateTime local, TimeZoneInfo zone) {
      var time = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
      if (zone.IsInvalidTime(time))
         return null;
      return TimeZoneInfo.ConvertTimeToUtc(time, zone);
   }

   // Default for a new test drive. The current time would already be in the
   // past when the user saves. Adding in UTC skips the missing hour in spring.
   public static DateTime NextFullHour(DateTime utcNow, TimeZoneInfo zone) {
      var sinceFullHour = ToLocal(utcNow, zone).Ticks % TimeSpan.TicksPerHour;
      return ToLocal(utcNow.AddTicks(TimeSpan.TicksPerHour - sinceFullHour), zone);
   }

   public static string Text(DateTime utc, TimeZoneInfo zone) =>
      ToLocal(utc, zone).ToString(Format, CultureInfo.InvariantCulture);
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Die API speichert und sendet Zeiten in UTC. Menschen sehen Ortszeit.
 *   Umgerechnet wird nur an der Grenze zur Oberfläche.
 * - Browser und Client-Server laufen hier auf demselben Rechner. Darum
 *   genügt die Zeitzone des Servers (TimeZoneInfo.Local).
 * - Sommerzeit: Am Tag der Umstellung fehlt eine Stunde. 02:30 gibt es dann
 *   nicht. IsInvalidTime erkennt das vor dem Umrechnen, die Seite meldet
 *   einen Eingabefehler statt abzustürzen.
 * - Eine neue Probefahrt ist mit der nächsten vollen Stunde vorbelegt. Die
 *   aktuelle Zeit läge beim Speichern schon in der Vergangenheit.
 * - Die Zeitzone ist ein Parameter. So prüfen die Tests Sommer- und
 *   Winterzeit unabhängig vom Rechner, auf dem sie laufen.
 */
