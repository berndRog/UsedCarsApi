using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Core;

namespace UsedCarsClient.Api.Contracts;

public interface IImageClient {
   Task<Result<ImageUrlDto>> UploadAsync(
      Stream stream,
      string fileName,
      string contentType,
      CancellationToken ct = default
   );
}
