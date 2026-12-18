using System.Net.Http.Headers;
using System.Text.Json;
using UsedCarsClient.Api.Contracts;
using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Api.Errors;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Clients;

public sealed class ImageClient(
   HttpClient http,
   JsonSerializerOptions json,
   ILogger<ImageClient> logger
) : BaseApiClient(http, json, logger), IImageClient {

   // The stream is sent as it is read and never copied into memory.
   public async Task<Result<ImageUrlDto>> UploadAsync(
      Stream stream,
      string fileName,
      string contentType,
      CancellationToken ct = default
   ) {
      // An empty or broken media type would throw in the header setter.
      if (!MediaTypeHeaderValue.TryParse(contentType, out var mediaType))
         return Result<ImageUrlDto>.Failure(
            new ApiError(0, "Unsupported media type", ErrorCode: "image.type_unsupported")
         );

      var file = new StreamContent(stream);
      file.Headers.ContentType = mediaType;
      using var content = new MultipartFormDataContent();
      content.Add(file, "file", fileName);

      return await SendAsync<ImageUrlDto>(
         () => _http.PostAsync($"{Base}/images", content, ct), ct
      );
   }
}
