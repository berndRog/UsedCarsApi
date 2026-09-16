using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.Images._2_Application.Dtos;

namespace UsedCarsApi._3_Core.Cars._1_Ports;

public interface ICarImageUseCases {
   Task<Result<CarDto>> UploadAsync(
      Guid carId,
      ImageUpload upload,
      string imageBaseUrl,
      CancellationToken ct
   );

   Task<Result<CarDto>> DeleteAsync(
      Guid carId,
      string fileName,
      string imageBaseUrl,
      CancellationToken ct
   );
}
