using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;

namespace UsedCarsApi._3_Core.TDrives._1_Ports;

public interface ITDriveReadModel {
   Task<Result<IReadOnlyList<TDriveDto>>> SelectAllAsync(CancellationToken ct);
   Task<Result<IReadOnlyList<TDriveListItemDto>>> SelectListItemsAsync(CancellationToken ct);
   Task<Result<int>> CountAsync(CancellationToken ct);
   Task<Result<TDriveDto>> FindByIdAsync(Guid id, CancellationToken ct);
}
