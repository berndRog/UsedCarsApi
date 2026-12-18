using System.Net.Http.Json;
using System.Text.Json;
using UsedCarsClient.Api.Contracts;
using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Clients;

public sealed class CarClient(
   HttpClient http,
   JsonSerializerOptions json,
   ILogger<CarClient> logger
) : BaseApiClient(http, json, logger), ICarClient {
   private const string Cars = Base + "/cars";

   public Task<Result<IReadOnlyList<CarDto>>> GetAllAsync(CancellationToken ct = default) =>
      SendAsync<IReadOnlyList<CarDto>>(() => _http.GetAsync(Cars, ct), ct);

   // One request for the whole list: seller name and main image are included.
   public Task<Result<IReadOnlyList<CarListItemDto>>> GetListItemsAsync(CancellationToken ct = default) =>
      SendAsync<IReadOnlyList<CarListItemDto>>(() => _http.GetAsync($"{Cars}/list-items", ct), ct);

   public Task<Result<CarDto>> GetByIdAsync(Guid id, CancellationToken ct = default) =>
      SendAsync<CarDto>(() => _http.GetAsync($"{Cars}/{id}", ct), ct);

   public Task<Result<CarDto>> CreateAsync(CarDto dto, CancellationToken ct = default) =>
      SendAsync<CarDto>(() => _http.PostAsJsonAsync(Cars, dto, _json, ct), ct);

   public Task<Result<CarDto>> UpdateAsync(Guid id, CarDto dto, CancellationToken ct = default) =>
      SendAsync<CarDto>(() => _http.PutAsJsonAsync($"{Cars}/{id}", dto, _json, ct), ct);

   public Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default) =>
      SendAsync<bool>(() => _http.DeleteAsync($"{Cars}/{id}", ct), ct);
}
