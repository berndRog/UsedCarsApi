using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;

namespace UsedCarsApi._3_Core.TDrives._1_Ports;

public interface ITDriveUseCases {
   Task<Result<TDriveDto>> CreateAsync(TDriveDto dto, CancellationToken ct);
   Task<Result<TDriveDto>> UpdateAsync(Guid id, TDriveDto dto, CancellationToken ct);
   Task<Result> DeleteAsync(Guid id, CancellationToken ct);
}
