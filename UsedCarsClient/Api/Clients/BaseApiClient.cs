using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using UsedCarsClient.Api.Errors;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Clients;

public abstract class BaseApiClient(
   HttpClient http,
   JsonSerializerOptions json,
   ILogger logger
) {
   protected const string Base = "usedcarsapi/v1";

   protected readonly HttpClient _http = http;
   protected readonly JsonSerializerOptions _json = json;

   // Turns every outcome into a Result, so pages never see an exception.
   protected async Task<Result<T>> SendAsync<T>(
      Func<Task<HttpResponseMessage>> send,
      CancellationToken ct = default
   ) {
      HttpResponseMessage response;
      try {
         response = await send();
      }
      catch (Exception ex) {
         // No response at all: server stopped, wrong port or timeout.
         logger.LogWarning(ex, "UsedCarsApi is not reachable");
         return Result<T>.Failure(new ApiError(0, "Network error", ex.Message));
      }

      // The response holds a connection until it is disposed.
      using (response) {
         if (!response.IsSuccessStatusCode) {
            var error = await ToApiErrorAsync(response, ct);
            logger.LogWarning("UsedCarsApi error {Status} {Code}", error.Status, error.ErrorCode);
            return Result<T>.Failure(error);
         }

         // DELETE answers 204 without a body.
         if (response.StatusCode == HttpStatusCode.NoContent && typeof(T) == typeof(bool))
            return Result<T>.Success((T)(object)true);

         try {
            var value = await response.Content.ReadFromJsonAsync<T>(_json, ct);
            if (value is not null)
               return Result<T>.Success(value);
         }
         catch (Exception ex) {
            logger.LogWarning(ex, "Response from UsedCarsApi is no valid JSON");
         }
         return Result<T>.Failure(
            new ApiError((int)response.StatusCode, "Invalid response payload")
         );
      }
   }

   private async Task<ApiError> ToApiErrorAsync(
      HttpResponseMessage response,
      CancellationToken ct
   ) {
      var status = (int)response.StatusCode;
      try {
         // Errors are ProblemDetails. code and freeFrom are extra fields.
         var problem = await response.Content.ReadFromJsonAsync<ProblemJson>(_json, ct);
         return new ApiError(
            status,
            problem?.Title ?? $"HTTP {status}",
            problem?.Detail,
            problem?.Code,
            problem?.FreeFrom
         );
      }
      catch (Exception) {
         // For example an HTML page from a proxy.
         return new ApiError(status, $"HTTP {status}");
      }
   }

   private sealed record ProblemJson(
      string? Title,
      string? Detail,
      string? Code,
      DateTime? FreeFrom
   );
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Alle Clients senden über SendAsync. Fehlerbehandlung steht damit an
 *   genau einer Stelle.
 * - Die Seiten erhalten immer ein Result: entweder einen Wert oder einen
 *   ApiError. Eine Exception erreicht die Oberfläche nicht.
 * - Drei Fehlerarten werden unterschieden: keine Antwort (Status 0),
 *   Fehlerantwort des Servers (ProblemDetails mit code) und eine Antwort,
 *   die kein gültiges JSON enthält.
 * - code ist für das Programm gedacht, Title und Detail für Menschen. Die
 *   Oberfläche wählt ihre deutschen Meldungen anhand von code.
 * - freeFrom zeigt, wie ein Fehler zusätzliche Werte mitliefern kann.
 * - using (response) gibt die Verbindung zurück, sobald die Antwort gelesen ist.
 */
