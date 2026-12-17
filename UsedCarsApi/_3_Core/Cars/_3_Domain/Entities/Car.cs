using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Entities;
using UsedCarsApi._3_Core.Cars._3_Domain.Errors;

namespace UsedCarsApi._3_Core.Cars._3_Domain.Entities;

public sealed class Car : AggregateRoot {
   public const int TextMaxLength = 50;
   public const int ImageUrlMaxLength = 2048;

   private readonly List<CarImage> _images = [];

   public string Manufacturer { get; private set; } = string.Empty;
   public string Model { get; private set; } = string.Empty;
   public int? Price { get; private set; }
   public Guid PersonId { get; private set; }
   public IReadOnlyCollection<CarImage> Images => _images.AsReadOnly();
   public string DisplayName => $"{Manufacturer} {Model}".Trim();

   private Car() {
   }

   private Car(
      Guid id,
      string manufacturer,
      string model,
      int? price,
      Guid personId
   ) {
      Id = id;
      Manufacturer = manufacturer;
      Model = model;
      Price = price;
      PersonId = personId;
   }

   public static Result<Car> Create(
      Guid id,
      string manufacturer,
      string model,
      int? price,
      Guid personId,
      IReadOnlyList<string> imagePaths,
      DateTime createdAt
   ) {
      var validation = ValidateAndNormalize(manufacturer, model, price, personId);
      if (validation.IsFailure)
         return Result<Car>.Failure(validation.Error);

      var values = validation.Value;
      var car = new Car(id, values.Manufacturer, values.Model, price, personId);
      car.ReplaceImages(imagePaths);
      car.Initialize(createdAt);
      return Result<Car>.Success(car);
   }

   public Result Update(
      string manufacturer,
      string model,
      int? price,
      Guid personId,
      IReadOnlyList<string> imagePaths,
      DateTime updatedAt
   ) {
      var validation = ValidateAndNormalize(manufacturer, model, price, personId);
      if (validation.IsFailure)
         return Result.Failure(validation.Error);

      Manufacturer = validation.Value.Manufacturer;
      Model = validation.Value.Model;
      Price = price;
      PersonId = personId;
      ReplaceImages(imagePaths);
      Touch(updatedAt);
      return Result.Success();
   }

   // The list replaces all images. Its order becomes the Position, from 0.
   private void ReplaceImages(IReadOnlyList<string> imagePaths) {
      _images.Clear();
      for (var position = 0; position < imagePaths.Count; position++)
         _images.Add(new CarImage(Guid.NewGuid(), Id, imagePaths[position], position));
   }

   private static Result<NormalizedCar> ValidateAndNormalize(
      string manufacturer,
      string model,
      int? price,
      Guid personId
   ) {
      var normalizedManufacturer = manufacturer?.Trim() ?? string.Empty;
      var normalizedModel = model?.Trim() ?? string.Empty;

      if (normalizedManufacturer.Length == 0)
         return Result<NormalizedCar>.Failure(CarErrors.ManufacturerRequired);
      if (normalizedManufacturer.Length > TextMaxLength)
         return Result<NormalizedCar>.Failure(CarErrors.ManufacturerTooLong);
      if (normalizedModel.Length == 0)
         return Result<NormalizedCar>.Failure(CarErrors.ModelRequired);
      if (normalizedModel.Length > TextMaxLength)
         return Result<NormalizedCar>.Failure(CarErrors.ModelTooLong);
      if (price is < 0)
         return Result<NormalizedCar>.Failure(CarErrors.PriceInvalid);
      if (personId == Guid.Empty)
         return Result<NormalizedCar>.Failure(CarErrors.SellerRequired);

      return Result<NormalizedCar>.Success(
         new NormalizedCar(normalizedManufacturer, normalizedModel)
      );
   }

   private sealed record NormalizedCar(string Manufacturer, string Model);
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Create und Update erhalten die geprüften Bildpfade als geordnete Liste.
 * - PUT ersetzt die Bilder vollständig. Die Reihenfolge der Liste wird zur
 *   Position der Bilder.
 * - Die Prüfung der Bild-URLs erfolgt vorher im Use Case, weil sie den
 *   Speicher kennen muss.
 */
