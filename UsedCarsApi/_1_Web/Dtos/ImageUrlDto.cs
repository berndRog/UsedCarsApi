namespace UsedCarsApi._1_Web.Dtos;

/// <summary>Response to a successful image upload.</summary>
/// <param name="ImageUrl" example="http://localhost:5082/usedcarsapi/v1/images/4baf0c3e9d2a4f7c8b1e6a5d3c2b1a09.png">
/// Absolute URL of the stored image.
/// </param>
public sealed record ImageUrlDto(string ImageUrl);
