using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Contracts;

public interface ITDriveClient {
   Task<Result<IReadOnlyList<TDriveListItemDto>>> GetListItemsAsync(CancellationToken ct = default);
   Task<Result<TDriveDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
   Task<Result<TDriveDto>> CreateAsync(TDriveDto dto, CancellationToken ct = default);
   Task<Result<TDriveDto>> UpdateAsync(Guid id, TDriveDto dto, CancellationToken ct = default);
   Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default);
}
