using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;

namespace UsedCarsApi._3_Core.Cars._1_Ports;

public interface ICarUseCases {
   Task<Result<CarDto>> CreateAsync(CarDto dto, CancellationToken ct);
   Task<Result<CarDto>> UpdateAsync(Guid id, CarDto dto, CancellationToken ct);
   Task<Result> DeleteAsync(Guid id, string imageBaseUrl, CancellationToken ct);
}
