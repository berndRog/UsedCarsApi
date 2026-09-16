using Microsoft.EntityFrameworkCore;
using UsedCarsApi._4_Infrastructure.Persistence.Database;

namespace UsedCarsApi._4_Infrastructure;

public static class DatabaseInitialization {
   public static async Task InitializeDatabaseAsync(
      this IServiceProvider services
   ) {
      // Create a short-lived DI scope because AppDbContext is registered scoped.
      await using var scope = services.CreateAsyncScope();
      var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

      // Create the complete SQLite schema if no database exists yet.
      // All tables stay empty; clients may seed them through the public API.
      await dbContext.Database.EnsureCreatedAsync();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Die Initialisierung wird beim Programmstart explizit ausgeführt.
 * - EnsureCreated eignet sich für dieses einfache Lehrbeispiel ohne Migrationen.
 * - Die WebAPI erzeugt nur das Schema und keine fachlichen Beispieldaten.
 * - Die Fremdschlüssel bilden Person -> Car und Person/Car -> TDrive ab.
 * - CarImage speichert Reihenfolge und URL; die Bildbytes liegen im Dateisystem.
 */
