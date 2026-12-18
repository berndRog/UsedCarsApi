using System.ComponentModel.DataAnnotations;

namespace UsedCarsClient.Ui.Models;

// Start is local time. The page converts it to UTC with LocalTime.
public sealed class TDriveModel {
   [Required(ErrorMessage = "Bitte einen Fahrer auswählen.")]
   public Guid? PersonId { get; set; }

   [Required(ErrorMessage = "Bitte ein Fahrzeug auswählen.")]
   public Guid? CarId { get; set; }

   [Required(ErrorMessage = "Bitte den Beginn eingeben.")]
   public DateTime? Start { get; set; }

   public bool IsCompleted { get; set; }
}
