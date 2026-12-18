using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Contracts;

public interface ICarClient {
   Task<Result<IReadOnlyList<CarDto>>> GetAllAsync(CancellationToken ct = default);
   Task<Result<IReadOnlyList<CarListItemDto>>> GetListItemsAsync(CancellationToken ct = default);
   Task<Result<CarDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
   Task<Result<CarDto>> CreateAsync(CarDto dto, CancellationToken ct = default);
   Task<Result<CarDto>> UpdateAsync(Guid id, CarDto dto, CancellationToken ct = default);
   Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default);
}
