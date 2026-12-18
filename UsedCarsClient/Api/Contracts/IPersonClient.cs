using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Contracts;

public interface IPersonClient {
   Task<Result<IReadOnlyList<PersonDto>>> GetAllAsync(CancellationToken ct = default);
   Task<Result<int>> CountAsync(CancellationToken ct = default);
   Task<Result<PersonDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
   Task<Result<IReadOnlyList<CarDto>>> GetCarsAsync(Guid id, CancellationToken ct = default);
   Task<Result<PersonDto>> CreateAsync(PersonDto dto, CancellationToken ct = default);
   Task<Result<PersonDto>> UpdateAsync(Guid id, PersonDto dto, CancellationToken ct = default);
   Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default);
}
