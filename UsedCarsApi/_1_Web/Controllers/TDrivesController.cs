using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using UsedCarsApi._1_Web.Common;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;
using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;

namespace UsedCarsApi._1_Web.Controllers;

[ApiVersion("1.0")]
[Route("usedcarsapi/v{version:apiVersion}/tdrives")]
[ApiController]
public sealed class TDrivesController(
   ITDriveReadModel readModel,
   ITDriveUseCases useCases
) : ControllerBase {
   [HttpGet(Name = "TDrives_GetAll")]
   [ProducesResponseType(typeof(IReadOnlyList<TDriveDto>), StatusCodes.Status200OK)]
   public async Task<ActionResult<IReadOnlyList<TDriveDto>>> GetAllAsync(CancellationToken ct) {
      var result = await readModel.SelectAllAsync(ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpGet("count", Name = "TDrives_Count")]
   [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
   public async Task<ActionResult<int>> CountAsync(CancellationToken ct) {
      var result = await readModel.CountAsync(ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpGet("{id:guid}", Name = "TDrives_GetById")]
   [ProducesResponseType(typeof(TDriveDto), StatusCodes.Status200OK)]
   public async Task<ActionResult<TDriveDto>> GetByIdAsync(Guid id, CancellationToken ct) {
      var result = await readModel.FindByIdAsync(id, ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpPost(Name = "TDrives_Create")]
   [Consumes("application/json")]
   [ProducesResponseType(typeof(TDriveDto), StatusCodes.Status201Created)]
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

   [HttpPut("{id:guid}", Name = "TDrives_Update")]
   [Consumes("application/json")]
   public async Task<ActionResult<TDriveDto>> UpdateAsync(
      Guid id,
      [FromBody] TDriveDto dto,
      CancellationToken ct
   ) {
      var result = await useCases.UpdateAsync(id, dto, ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpDelete("{id:guid}", Name = "TDrives_Delete")]
   [ProducesResponseType(StatusCodes.Status204NoContent)]
   public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken ct) {
      var result = await useCases.DeleteAsync(id, ct);
      return result.IsSuccess ? NoContent() : ToError(result.Error.Status, result.Error);
   }

   private ObjectResult ToError(WebErrorStatus status, DomainError error) {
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
 */
