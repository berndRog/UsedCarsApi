using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;

namespace UsedCarsApi._3_Core.Cars._3_Domain.Errors;

public static class CarErrors {
   public static readonly DomainError IdAlreadyExists =
      new("car.id_exists", "A car with this id already exists.", WebErrorStatus.Conflict);
   public static readonly DomainError CarNotFound =
      new("car.not_found", "The car was not found.", WebErrorStatus.NotFound);
   public static readonly DomainError ImageNotFound =
      new("car.image_not_found", "The car image was not found.", WebErrorStatus.NotFound);
   public static readonly DomainError ManufacturerRequired =
      new("car.manufacturer_required", "Manufacturer is required.", WebErrorStatus.BadRequest);
   public static readonly DomainError ManufacturerTooLong =
      new("car.manufacturer_too_long", "Manufacturer is too long.", WebErrorStatus.BadRequest);
   public static readonly DomainError ModelRequired =
      new("car.model_required", "Model is required.", WebErrorStatus.BadRequest);
   public static readonly DomainError ModelTooLong =
      new("car.model_too_long", "Model is too long.", WebErrorStatus.BadRequest);
   public static readonly DomainError PriceInvalid =
      new("car.price_invalid", "Price must not be negative.", WebErrorStatus.BadRequest);
   public static readonly DomainError SellerRequired =
      new("car.seller_required", "A car requires a seller.", WebErrorStatus.BadRequest);
   public static readonly DomainError SellerNotFound =
      new("car.seller_not_found", "The seller was not found.", WebErrorStatus.BadRequest);
   public static readonly DomainError HasTestDrives =
      new("car.has_test_drives", "A car with test drives cannot be deleted.", WebErrorStatus.Conflict);
   public static readonly DomainError ImageUrlInvalid =
      new("car.image_url_invalid", "Image URL is invalid or too long.", WebErrorStatus.BadRequest);
}
