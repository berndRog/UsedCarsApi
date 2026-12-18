using System.ComponentModel.DataAnnotations;
using UsedCarsClient.Api.Dtos;

namespace UsedCarsClient.Ui.Models;

public sealed class PersonModel {
   [Required(ErrorMessage = "Bitte den Vornamen eingeben.")]
   [StringLength(50, MinimumLength = 2, ErrorMessage = "Der Vorname muss 2 bis 50 Zeichen lang sein.")]
   public string? FirstName { get; set; }

   [Required(ErrorMessage = "Bitte den Nachnamen eingeben.")]
   [StringLength(50, MinimumLength = 2, ErrorMessage = "Der Nachname muss 2 bis 50 Zeichen lang sein.")]
   public string? LastName { get; set; }

   // [EmailAddress] would accept a@b. The server needs a dot in the domain.
   [RegularExpression(@"^\s*[^@\s]+@[^@\s]+\.[^@\s]+\s*$",
      ErrorMessage = "Bitte eine gültige E-Mail-Adresse eingeben, z. B. ada@example.org.")]
   public string? Email { get; set; }

   // 7 to 15 digits. A plus sign only at the start, otherwise spaces and ( ) / - .
   [RegularExpression(@"^(?=(?:\D*\d){7,15}\D*$)\s*\+?[0-9 ()/.\-]+$",
      ErrorMessage = "Die Telefonnummer braucht 7 bis 15 Ziffern. Erlaubt sind + am Anfang, Leerzeichen und ( ) / - .")]
   public string? Phone { get; set; }

   public string? ImageUrl { get; set; }

   public static PersonModel FromDto(PersonDto dto) => new() {
      FirstName = dto.FirstName,
      LastName = dto.LastName,
      Email = dto.Email,
      Phone = dto.Phone,
      ImageUrl = dto.ImageUrl
   };

   // PUT replaces everything, so ImageUrl is always sent, also as null.
   public PersonDto ToDto(Guid id) => new(
      id,
      FirstName?.Trim() ?? "",
      LastName?.Trim() ?? "",
      NullIfEmpty(Email),
      NullIfEmpty(Phone),
      ImageUrl
   );

   private static string? NullIfEmpty(string? text) =>
      string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
