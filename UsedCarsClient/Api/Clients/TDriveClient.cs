using System.Net.Http.Json;
using System.Text.Json;
using UsedCarsClient.Api.Contracts;
using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Clients;

public sealed class TDriveClient(
   HttpClient http,
   JsonSerializerOptions json,
   ILogger<TDriveClient> logger
) : BaseApiClient(http, json, logger), ITDriveClient {
   private const string TDrives = Base + "/tdrives";

   // One request for the whole list: driver and car names are included.
   public Task<Result<IReadOnlyList<TDriveListItemDto>>> GetListItemsAsync(CancellationToken ct = default) =>
      SendAsync<IReadOnlyList<TDriveListItemDto>>(() => _http.GetAsync($"{TDrives}/list-items", ct), ct);

   public Task<Result<TDriveDto>> GetByIdAsync(Guid id, CancellationToken ct = default) =>
      SendAsync<TDriveDto>(() => _http.GetAsync($"{TDrives}/{id}", ct), ct);

   public Task<Result<TDriveDto>> CreateAsync(TDriveDto dto, CancellationToken ct = default) =>
      SendAsync<TDriveDto>(() => _http.PostAsJsonAsync(TDrives, dto, _json, ct), ct);

   public Task<Result<TDriveDto>> UpdateAsync(Guid id, TDriveDto dto, CancellationToken ct = default) =>
      SendAsync<TDriveDto>(() => _http.PutAsJsonAsync($"{TDrives}/{id}", dto, _json, ct), ct);

   public Task<Result<bool>> DeleteAsync(Guid id, CancellationToken ct = default) =>
      SendAsync<bool>(() => _http.DeleteAsync($"{TDrives}/{id}", ct), ct);
}
