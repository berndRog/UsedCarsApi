using UsedCarsApi._2_BuildingBlocks._3_Domain.Entities;

namespace UsedCarsApi._3_Core.Cars._3_Domain.Entities;

// A CarImage belongs to the Car aggregate and has no independent lifecycle.
public sealed class CarImage : Entity {
   public Guid CarId { get; private set; }
   public string ImageUrl { get; private set; } = string.Empty;
   public int Position { get; private set; }

   private CarImage() {
   }

   internal CarImage(
      Guid id,
      Guid carId,
      string imageUrl,
      int position
   ) {
      Id = id;
      CarId = carId;
      ImageUrl = imageUrl;
      Position = position;
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Mehrere Fahrzeugbilder sind abhängige Entities innerhalb des Car-Aggregats.
 * - Position erhält die vom Client erwartete Bildreihenfolge.
 * - Die Binärdaten bleiben weiterhin außerhalb der relationalen Datenbank.
 */
