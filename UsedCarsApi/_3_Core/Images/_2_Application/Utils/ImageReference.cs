using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;
using UsedCarsApi._3_Core.Images._1_Ports;

namespace UsedCarsApi._3_Core.Images._2_Application.Utils;

public sealed class ImageReference(IImageFileStorage storage) {
   public const string ImagesPath = "/usedcarsapi/v1/images";

   public static string BuildPath(string fileName) => $"{ImagesPath}/{fileName}";

   // The caller passes its own error, e.g. person.image_url_invalid.
   public Result<string?> Resolve(string? imageUrl, DomainError invalid) {
      if (string.IsNullOrWhiteSpace(imageUrl))
         return Result<string?>.Success(null);

      if (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) ||
          uri.Scheme is not ("http" or "https")) {
         return Result<string?>.Failure(invalid);
      }

      // Skip the host check because the same server can use several addresses.
      var prefix = ImagesPath + "/";
      if (!uri.AbsolutePath.StartsWith(prefix, StringComparison.Ordinal))
         return Result<string?>.Failure(invalid);

      var fileName = uri.AbsolutePath[prefix.Length..].ToLowerInvariant();
      if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(fileName), "N", out _) ||
          !storage.Exists(fileName)) {
         return Result<string?>.Failure(invalid);
      }

      return Result<string?>.Success(BuildPath(fileName));
   }

   // A list is valid only if every entry is valid. The order is kept.
   public Result<IReadOnlyList<string>> ResolveAll(
      IReadOnlyList<string>? imageUrls,
      DomainError invalid
   ) {
      var paths = new List<string>();
      foreach (var imageUrl in imageUrls ?? []) {
         var path = Resolve(imageUrl, invalid);
         if (path.IsFailure)
            return Result<IReadOnlyList<string>>.Failure(path.Error);
         // An empty entry in a list is no image reference.
         if (path.Value is null)
            return Result<IReadOnlyList<string>>.Failure(invalid);
         paths.Add(path.Value);
      }
      return Result<IReadOnlyList<string>>.Success(paths);
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Person und Auto prüfen ihre Bild-URLs mit derselben Klasse.
 * - Der Aufrufer bestimmt den Fehlercode. So bleibt die Prüfung an einer Stelle.
 * - Der relative Pfad verweist unabhängig von der Serveradresse auf das Bild.
 * - Die Web-Schicht kennt die Adresse der aktuellen Anfrage.
 * - Der Storage-Port prüft, ob die Datei existiert.
 */
