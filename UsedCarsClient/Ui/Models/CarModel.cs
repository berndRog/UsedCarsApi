using System.ComponentModel.DataAnnotations;
using UsedCarsClient.Api.Dtos;

namespace UsedCarsClient.Ui.Models;

public sealed class CarModel {
   public const int MaxImages = 8;

   [Required(ErrorMessage = "Bitte den Hersteller eingeben.")]
   [StringLength(50, MinimumLength = 1, ErrorMessage = "Der Hersteller darf höchstens 50 Zeichen lang sein.")]
   public string? Manufacturer { get; set; }

   [Required(ErrorMessage = "Bitte das Modell eingeben.")]
   [StringLength(50, MinimumLength = 1, ErrorMessage = "Das Modell darf höchstens 50 Zeichen lang sein.")]
   public string? Model { get; set; }

   [Range(0, int.MaxValue, ErrorMessage = "Der Preis darf nicht negativ sein.")]
   public int? Price { get; set; }

   [Required(ErrorMessage = "Bitte einen Verkäufer auswählen.")]
   public Guid? PersonId { get; set; }

   // The order is the display order. The first image is the main image.
   [Length(1, MaxImages, ErrorMessage = "Bitte mindestens 1 Bild und bis zu 8 Bilder hinzufügen.")]
   public List<string> ImageUrls { get; set; } = [];

   public static CarModel FromDto(CarDto dto) => new() {
      Manufacturer = dto.Manufacturer,
      Model = dto.Model,
      Price = dto.Price,
      PersonId = dto.PersonId,
      ImageUrls = [.. dto.ImageUrls ?? []]
   };

   // PUT replaces everything, so the full image list is always sent.
   public CarDto ToDto(Guid id) => new(
      id,
      Manufacturer?.Trim() ?? "",
      Model?.Trim() ?? "",
      Price,
      [.. ImageUrls],
      PersonId ?? Guid.Empty
   );
}
