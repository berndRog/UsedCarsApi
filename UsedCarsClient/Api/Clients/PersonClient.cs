using System.Net.Http.Json;
using System.Text.Json;
using UsedCarsClient.Api.Contracts;
using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Clients;

public sealed class PersonClient(
   HttpClient http,
   JsonSerializerOptions json,
   ILogger<PersonClient> logger
) : BaseApiClient(http, json, logger), IPersonClient {
   private const string People = Base + "/people";

   public Task<Result<IReadOnlyList<PersonDto>>> GetAllAsync(CancellationToken ct = default) =>
      SendAsync<IReadOnlyList<PersonDto>>(() => _http.GetAsync(People, ct), ct);

   public Task<Result<int>> CountAsync(CancellationToken ct = default) =>
      SendAsync<int>(() => _http.GetAsync($"{People}/count", ct), ct);

   public Task<Result<PersonDto>> GetByIdAsync(Guid id, CancellationToken ct = default) =>
      SendAsync<PersonDto>(() => _http.GetAsync($"{People}/{id}", ct), ct);

   public Task<Result<IReadOnlyList<CarDto>>> GetCarsAsync(Guid id, CancellationToken ct = default) =>
      SendAsync<IReadOnlyList<CarDto>>(() => _http.GetAsync($"{People}/{id}/cars", ct), ct);

   public Task<Result<PersonDto>> CreateAsync(PersonDto dto, CancellationToken ct = default) =>
      SendAsync<PersonDto>(() => _http.PostAsJsonAsync(People, dto, _json, ct), ct);

   public Task<Result<PersonDto>> UpdateAsync(Guid id, PersonDto dto, CancellationToken ct = default) =>
      SendAsync<PersonDto>(() => _http.PutAsJsonAsync($"{People}/{id}", dto, _json, ct), ct);

   public Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default) =>
      SendAsync<bool>(() => _http.DeleteAsync($"{People}/{id}", ct), ct);
}
