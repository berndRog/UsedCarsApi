using System.Net.Mime;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using UsedCarsApi._1_Web.Common;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;
using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;

namespace UsedCarsApi._1_Web.Controllers;

/// <summary>Reads, creates, replaces and deletes test drives as JSON.</summary>
/// <remarks>
/// A test drive connects one person with one car. start is a UTC timestamp
/// with the suffix Z, e.g. 2030-10-20T15:00:00Z.
/// </remarks>
[ApiVersion("1.0")]
[Route("usedcarsapi/v{version:apiVersion}/tdrives")]
[ApiController]
public sealed class TDrivesController(
   ITDriveReadModel readModel,
   ITDriveUseCases useCases
) : ControllerBase {

   /// <summary>Returns all test drives.</summary>
   /// <remarks>Open test drives come first, each group sorted by start.</remarks>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">All stored test drives.</response>
   [HttpGet(Name = "TDrives_GetAll")]
   [ProducesResponseType(
      typeof(IReadOnlyList<TDriveDto>), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   public async Task<ActionResult<IReadOnlyList<TDriveDto>>> GetAllAsync(
      CancellationToken ct
   ) {
      var result = await readModel.SelectAllAsync(ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   /// <summary>Returns all test drives as list rows ready for display.</summary>
   /// <remarks>
   /// Each row contains the full name of the driver and the display name of the
   /// car. Open test drives come first, each group sorted by start. The list is
   /// empty if no test drive is stored.
   /// </remarks>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">All test drives as list rows.</response>
   [HttpGet("list-items", Name = "TDrives_GetListItems")]
   [ProducesResponseType(
      typeof(IReadOnlyList<TDriveListItemDto>), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   public async Task<ActionResult<IReadOnlyList<TDriveListItemDto>>> GetListItemsAsync(
      CancellationToken ct
   ) {
      var result = await readModel.SelectListItemsAsync(ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   /// <summary>Returns the number of stored test drives.</summary>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">The number of test drives as a JSON number.</response>
   [HttpGet("count", Name = "TDrives_Count")]
   [ProducesResponseType(
      typeof(int), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   public async Task<ActionResult<int>> CountAsync(
      CancellationToken ct
   ) {
      var result = await readModel.CountAsync(ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   /// <summary>Returns one test drive.</summary>
   /// <param name="id">UUID of the test drive.</param>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">The requested test drive.</response>
   /// <response code="404">No test drive has this UUID. Code: tdrive.not_found.</response>
   [HttpGet("{id:guid}", Name = "TDrives_GetById")]
   [ProducesResponseType(
      typeof(TDriveDto), StatusCodes.Status200OK,
      MediaTypeNames.Application.Json
   )]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status404NotFound,
      MediaTypeNames.Application.ProblemJson
   )]
   public async Task<ActionResult<TDriveDto>> GetByIdAsync(
      [FromRoute] Guid id,
      CancellationToken ct
   ) {
      var result = await readModel.FindByIdAsync(id, ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   /// <summary>Creates a test drive.</summary>
   /// <remarks>
   /// The start of a planned test drive must be later than the current time of
   /// the server. A completed test drive may lie in the past.
   ///
   /// The start times of two test drives of the same car must lie more than
   /// 30 minutes apart. Completed test drives count as well. Other cars do not
   /// matter, even for the same person.
   ///
   /// If the car is booked, status 409 contains the code tdrive.car_booked and
   /// freeFrom, the next free start time in UTC.
   ///
   /// Possible codes for status 400:
   /// - tdrive.person_required, tdrive.person_not_found
   /// - tdrive.car_required, tdrive.car_not_found
   /// - tdrive.start_required, tdrive.start_not_utc
   /// - tdrive.start_in_past: the test drive is planned and start is not in the future
   /// </remarks>
   /// <param name="dto">The test drive to create.</param>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="201">The created test drive. Location contains its URL.</response>
   /// <response code="400">A value is missing or invalid. Nothing was stored.</response>
   /// <response code="409">
   /// The UUID is already in use (tdrive.id_exists) or the car is booked
   /// (tdrive.car_booked with freeFrom).
   /// </response>
   [HttpPost(Name = "TDrives_Create")]
   [Consumes(MediaTypeNames.Application.Json)]
   [ProducesResponseType(
      typeof(TDriveDto), StatusCodes.Status201Created,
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
   public async Task<ActionResult<TDriveDto>> CreateAsync(
      [FromBody] TDriveDto dto,
      CancellationToken ct
   ) {
      var result = await useCases.CreateAsync(dto, ct);
      if (result.IsFailure)
         return ToError(result.Error.Status, result.Error);

      return CreatedAtRoute(
         "TDrives_GetById",
         new { id = result.Value.Id, version = "1" },
         result.Value
      );
   }

   /// <summary>Replaces the data of an existing test drive.</summary>
   /// <remarks>
   /// The 30-minute rule of POST applies. The test drive itself does not count.
   ///
   /// The start must be in the future only if it changes and the test drive is
   /// planned. A past test drive with an unchanged start can still be completed
   /// or given to another person.
   ///
   /// Status 400 uses the same codes as POST /tdrives, including
   /// tdrive.start_in_past.
   /// </remarks>
   /// <param name="id">UUID of the test drive to replace.</param>
   /// <param name="dto">The complete new data of the test drive.</param>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="200">The updated test drive.</response>
   /// <response code="400">A value is missing or invalid. The test drive is unchanged.</response>
   /// <response code="404">No test drive has this UUID. Code: tdrive.not_found.</response>
   /// <response code="409">
   /// The car is booked. Code: tdrive.car_booked with freeFrom. The test drive
   /// is unchanged.
   /// </response>
   [HttpPut("{id:guid}", Name = "TDrives_Update")]
   [Consumes(MediaTypeNames.Application.Json)]
   [ProducesResponseType(
      typeof(TDriveDto), StatusCodes.Status200OK,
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
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status409Conflict,
      MediaTypeNames.Application.ProblemJson
   )]
   public async Task<ActionResult<TDriveDto>> UpdateAsync(
      [FromRoute] Guid id,
      [FromBody] TDriveDto dto,
      CancellationToken ct
   ) {
      var result = await useCases.UpdateAsync(id, dto, ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   /// <summary>Deletes one test drive.</summary>
   /// <param name="id">UUID of the test drive to delete.</param>
   /// <param name="ct">Cancels the operation when the client disconnects.</param>
   /// <response code="204">The test drive was deleted. The response has no body.</response>
   /// <response code="404">No test drive has this UUID. Code: tdrive.not_found.</response>
   [HttpDelete("{id:guid}", Name = "TDrives_Delete")]
   [ProducesResponseType(StatusCodes.Status204NoContent)]
   [ProducesResponseType(
      typeof(ProblemDetails), StatusCodes.Status404NotFound,
      MediaTypeNames.Application.ProblemJson
   )]
   public async Task<IActionResult> DeleteAsync(
      [FromRoute] Guid id,
      CancellationToken ct
   ) {
      var result = await useCases.DeleteAsync(id, ct);
      return result.IsSuccess ? NoContent() : ToError(result.Error.Status, result.Error);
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
 * - TDrive wird als eigene REST-Ressource und nicht als versteckte Join-Tabelle behandelt.
 * - Start wird im JSON-Vertrag als UTC-Zeitpunkt mit Z übertragen.
 * - /tdrives/list-items liefert die Namen von Fahrer und Auto in jeder Zeile.
 * - 409 mit code und freeFrom erlaubt dem Client eine genaue Meldung, ohne den
 *   Text der Antwort zu lesen.
 */
