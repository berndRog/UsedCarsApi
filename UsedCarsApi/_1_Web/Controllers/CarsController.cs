using System.Net.Mime;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using UsedCarsApi._1_Web.Common;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;

namespace UsedCarsApi._1_Web.Controllers;

/// <summary>Reads, creates, replaces and deletes cars as JSON.</summary>
/// <remarks>
/// Images are uploaded separately through POST /images.
/// </remarks>
[ApiVersion("1.0")]
[Route("usedcarsapi/v{version:apiVersion}/cars")]
[ApiController]
public sealed class CarsController(
   ICarReadModel readModel,
   ICarUseCases useCases
) : ControllerBase {

   /// <summary>Returns all cars.</summary>
   /// <remarks>The list is sorted by manufacturer and model.</remarks>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">All stored cars.</response>
   [HttpGet(Name = "Cars_GetAll")]
   [ProducesResponseType(
      typeof(IReadOnlyList<CarDto>), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   public async Task<ActionResult<IReadOnlyList<CarDto>>> GetAllAsync(
      CancellationToken ct
   ) {
      var result = await readModel.SelectAllAsync(ct);
      if (result.IsSuccess)
         return Ok(result.Value.Select(Request.WithAbsoluteImageUrls).ToList());

      return ToError(result.Error.Status, result.Error);
   }

   /// <summary>Returns all cars as list rows ready for display.</summary>
   /// <remarks>
   /// Each row contains the display name, the first image, the price and the
   /// full name of the seller. The list is sorted by manufacturer and model. It
   /// is empty if no car is stored.
   /// </remarks>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">All cars as list rows with absolute image URLs.</response>
   [HttpGet("list-items", Name = "Cars_GetListItems")]
   [ProducesResponseType(
      typeof(IReadOnlyList<CarListItemDto>), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   public async Task<ActionResult<IReadOnlyList<CarListItemDto>>> GetListItemsAsync(
      CancellationToken ct
   ) {
      var result = await readModel.SelectListItemsAsync(ct);
      if (result.IsSuccess)
         return Ok(result.Value.Select(Request.WithAbsolutePrimaryImageUrl).ToList());

      return ToError(result.Error.Status, result.Error);
   }

   /// <summary>Returns the number of stored cars.</summary>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">The number of cars as a JSON number.</response>
   [HttpGet("count", Name = "Cars_Count")]
   [ProducesResponseType(
      typeof(int), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   public async Task<ActionResult<int>> CountAsync(
      CancellationToken ct
   ) {
      var result = await readModel.CountAsync(ct);
      if (result.IsSuccess)
         return Ok(result.Value);

      return ToError(result.Error.Status, result.Error);
   }

   /// <summary>Returns one car.</summary>
   /// <param name="id">UUID of the car.</param>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">The requested car.</response>
   /// <response code="404">No car has this UUID. Code: car.not_found.</response>
   [HttpGet("{id:guid}", Name = "Cars_GetById")]
   [ProducesResponseType(
      typeof(CarDto), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status404NotFound,
      MediaTypeNames.Application.ProblemJson
   )]
   public async Task<ActionResult<CarDto>> GetByIdAsync(
      [FromRoute] Guid id,
      CancellationToken ct
   ) {
      var result = await readModel.FindByIdAsync(id, ct);
      if (result.IsSuccess)
         return Ok(Request.WithAbsoluteImageUrls(result.Value));

      return ToError(result.Error.Status, result.Error);
   }

   /// <summary>Creates a car.</summary>
   /// <remarks>
   /// The client normally supplies the UUID. The server generates one if the id
   /// is missing or contains only zeros. The seller in personId must exist.
   ///
   /// To store a car with images, upload each image first and send the returned
   /// URLs in imageUrls. The order of the list is kept. Null, a missing list or
   /// an empty list means that the car has no images.
   ///
   /// Possible codes for status 400:
   /// - car.manufacturer_required, car.manufacturer_too_long
   /// - car.model_required, car.model_too_long
   /// - car.price_invalid
   /// - car.seller_required, car.seller_not_found
   /// - car.image_url_invalid: at least one entry of imageUrls is invalid
   /// </remarks>
   /// <param name="dto">The car to create.</param>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="201">The created car. Location contains its URL.</response>
   /// <response code="400">A value is missing or invalid. Nothing was stored.</response>
   /// <response code="409">The UUID is already in use. Code: car.id_exists.</response>
   [HttpPost(Name = "Cars_Create")]
   [Consumes(MediaTypeNames.Application.Json)]
   [ProducesResponseType(
      typeof(CarDto), StatusCodes.Status201Created,
      MediaTypeNames.Application.Json
   )]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status400BadRequest,
      MediaTypeNames.Application.ProblemJson
   )]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status409Conflict,
      MediaTypeNames.Application.ProblemJson
   )]
   public async Task<ActionResult<CarDto>> CreateAsync(
      [FromBody] CarDto dto,
      CancellationToken ct
   ) {
      var result = await useCases.CreateAsync(dto, ct);
      if (result.IsFailure)
         return ToError(result.Error.Status, result.Error);

      return CreatedAtRoute(
         "Cars_GetById",
         new { id = result.Value.Id, version = "1" },
         Request.WithAbsoluteImageUrls(result.Value)
      );
   }

   /// <summary>Replaces the data of an existing car.</summary>
   /// <remarks>
   /// PUT replaces all values, including the image list. The UUID in the route
   /// selects the car. The id in the body is ignored.
   ///
   /// Handling of imageUrls:
   /// - Keep images: send their current URLs.
   /// - Change the order: send the URLs in the new order.
   /// - Add an image: upload it first and add its URL to the list.
   /// - Remove images: leave them out. Null or a missing list removes all.
   ///
   /// Removed image files remain in storage.
   ///
   /// Status 400 uses the same codes as POST /cars. If one URL is invalid, the
   /// car is unchanged.
   /// </remarks>
   /// <param name="id">UUID of the car to replace.</param>
   /// <param name="dto">The complete new data of the car.</param>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">The updated car.</response>
   /// <response code="400">A value is missing or invalid. The car is unchanged.</response>
   /// <response code="404">No car has this UUID. Code: car.not_found.</response>
   [HttpPut("{id:guid}", Name = "Cars_Update")]
   [Consumes(MediaTypeNames.Application.Json)]
   [ProducesResponseType(
      typeof(CarDto), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status400BadRequest,
      MediaTypeNames.Application.ProblemJson
   )]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status404NotFound,
      MediaTypeNames.Application.ProblemJson
   )]
   public async Task<ActionResult<CarDto>> UpdateAsync(
      [FromRoute] Guid id,
      [FromBody] CarDto dto,
      CancellationToken ct
   ) {
      var result = await useCases.UpdateAsync(id, dto, ct);
      if (result.IsFailure)
         return ToError(result.Error.Status, result.Error);

      return Ok(Request.WithAbsoluteImageUrls(result.Value));
   }

   /// <summary>Deletes one car.</summary>
   /// <remarks>
   /// A car with test drives cannot be deleted. The image files remain in
   /// storage.
   /// </remarks>
   /// <param name="id">UUID of the car to delete.</param>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="204">The car was deleted. The response has no body.</response>
   /// <response code="404">No car has this UUID. Code: car.not_found.</response>
   /// <response code="409">The car has test drives. Code: car.has_test_drives.</response>
   [HttpDelete("{id:guid}", Name = "Cars_Delete")]
   [ProducesResponseType(StatusCodes.Status204NoContent)]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status404NotFound,
      MediaTypeNames.Application.ProblemJson
   )]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status409Conflict,
      MediaTypeNames.Application.ProblemJson
   )]
   public async Task<IActionResult> DeleteAsync(
      [FromRoute] Guid id,
      CancellationToken ct
   ) {
      var result = await useCases.DeleteAsync(id, ct);
      if (result.IsFailure)
         return ToError(result.Error.Status, result.Error);

      return NoContent();
   }

   private ObjectResult ToError(
      WebErrorStatus status,
      DomainError error
   ) {
      var problem = DomainProblemDetailsFactory.FromDomainError(error, HttpContext);
      return status switch {
         WebErrorStatus.NotFound => NotFound(problem),
         WebErrorStatus.Conflict => Conflict(problem),
         WebErrorStatus.InternalServerError =>
            StatusCode(StatusCodes.Status500InternalServerError, problem),
         _ => BadRequest(problem)
      };
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Fahrzeugdaten und Bild-URLs werden zusammen als JSON gespeichert.
 * - Die Bilder selbst lädt der Client vorher über POST /images hoch.
 * - Die Antwort ergänzt Schema und Host der aktuellen Anfrage.
 * - /cars/list-items liefert fertige Zeilen für die Liste im Client. Den
 *   Namen des Verkäufers verbindet der Server.
 * - Route-Ids bestimmen die Ressource und nicht eine möglicherweise abweichende Body-Id.
 */
