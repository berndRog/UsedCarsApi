using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;

namespace UsedCarsApi._3_Core.Cars._2_Application.Mappings;

public static class CarMappings {
   public static CarDto ToCarDto(this Car car) =>
      new(
         car.Id,
         car.Manufacturer,
         car.Model,
         car.Price,
         car.Images.OrderBy(image => image.Position)
            .Select(image => image.ImageUrl)
            .ToList(),
         car.PersonId
      );
}
