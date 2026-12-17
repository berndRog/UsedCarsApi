using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;

namespace UsedCarsApi._3_Core.Cars._1_Ports;

public interface ICarReadModel {
   Task<Result<IReadOnlyList<CarDto>>> SelectAllAsync(CancellationToken ct);
   Task<Result<IReadOnlyList<CarListItemDto>>> SelectListItemsAsync(CancellationToken ct);
   Task<Result<int>> CountAsync(CancellationToken ct);
   Task<Result<CarDto>> FindByIdAsync(Guid id, CancellationToken ct);
   Task<Result<IReadOnlyList<CarDto>>> FindByPersonIdAsync(Guid personId, CancellationToken ct);
   Task<Result<IReadOnlyList<CarDto>>> FindTestDriveCarsByPersonIdAsync(Guid personId, CancellationToken ct);
}
