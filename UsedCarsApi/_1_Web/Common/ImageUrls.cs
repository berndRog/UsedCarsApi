using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http.Extensions;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.People._2_Application.Dtos;

namespace UsedCarsApi._1_Web.Common;

internal static class ImageUrls {
   [return: NotNullIfNotNull(nameof(path))]
   public static string? ToAbsoluteImageUrl(this HttpRequest request, string? path) =>
      path is null
         ? null
         : UriHelper.BuildAbsolute(request.Scheme, request.Host, request.PathBase, new PathString(path));

   public static PersonDto WithAbsoluteImageUrl(this HttpRequest request, PersonDto person) =>
      person with { ImageUrl = request.ToAbsoluteImageUrl(person.ImageUrl) };

   // Responses always contain a list, even if the request omitted it.
   public static CarDto WithAbsoluteImageUrls(this HttpRequest request, CarDto car) =>
      car with {
         ImageUrls = (car.ImageUrls ?? [])
            .Select(path => request.ToAbsoluteImageUrl(path))
            .ToList()
      };

   public static CarListItemDto WithAbsolutePrimaryImageUrl(this HttpRequest request, CarListItemDto item) =>
      item with { PrimaryImageUrl = request.ToAbsoluteImageUrl(item.PrimaryImageUrl) };
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Der relative Pfad in der Datenbank gilt für jede Adresse des Servers.
 * - Die Web-Schicht ergänzt den Host, weil sie die aktuelle Anfrage kennt.
 * - Personen und Autos verwenden dieselbe Umrechnung, auch in den
 *   Beziehungsabfragen unter /people/{id} und in der Liste /cars/list-items.
 */
