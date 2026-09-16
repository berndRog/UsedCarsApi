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
      DateTime createdAt
   ) {
      var validation = ValidateAndNormalize(manufacturer, model, price, personId);
      if (validation.IsFailure)
         return Result<Car>.Failure(validation.Error);

      var values = validation.Value;
      var car = new Car(id, values.Manufacturer, values.Model, price, personId);
      car.Initialize(createdAt);
      return Result<Car>.Success(car);
   }

   public Result Update(
      string manufacturer,
      string model,
      int? price,
      Guid personId,
      DateTime updatedAt
   ) {
      var validation = ValidateAndNormalize(manufacturer, model, price, personId);
      if (validation.IsFailure)
         return Result.Failure(validation.Error);

      Manufacturer = validation.Value.Manufacturer;
      Model = validation.Value.Model;
      Price = price;
      PersonId = personId;
      Touch(updatedAt);
      return Result.Success();
   }

   public Result<CarImage> AddImage(
      string imageUrl,
      DateTime updatedAt
   ) {
      var normalizedUrl = imageUrl?.Trim() ?? string.Empty;
      if (normalizedUrl.Length == 0 || normalizedUrl.Length > ImageUrlMaxLength)
         return Result<CarImage>.Failure(CarErrors.ImageUrlInvalid);

      var position = _images.Count == 0
         ? 0
         : _images.Max(image => image.Position) + 1;
      var image = new CarImage(Guid.NewGuid(), Id, normalizedUrl, position);
      _images.Add(image);
      Touch(updatedAt);
      return Result<CarImage>.Success(image);
   }

   public Result RemoveImage(
      Guid imageId,
      DateTime updatedAt
   ) {
      var image = _images.SingleOrDefault(item => item.Id == imageId);
      if (image is null)
         return Result.Failure(CarErrors.ImageNotFound);

      _images.Remove(image);
      Touch(updatedAt);
      return Result.Success();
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
