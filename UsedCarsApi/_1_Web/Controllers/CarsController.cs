using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using UsedCarsApi._1_Web.Common;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;

namespace UsedCarsApi._1_Web.Controllers;

[ApiVersion("1.0")]
[Route("usedcarsapi/v{version:apiVersion}/cars")]
[ApiController]
public sealed class CarsController(
   ICarReadModel readModel,
   ICarUseCases useCases
) : ControllerBase {
   [HttpGet(Name = "Cars_GetAll")]
   [ProducesResponseType(typeof(IReadOnlyList<CarDto>), StatusCodes.Status200OK)]
   public async Task<ActionResult<IReadOnlyList<CarDto>>> GetAllAsync(CancellationToken ct) {
      var result = await readModel.SelectAllAsync(ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpGet("count", Name = "Cars_Count")]
   [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
   public async Task<ActionResult<int>> CountAsync(CancellationToken ct) {
      var result = await readModel.CountAsync(ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpGet("{id:guid}", Name = "Cars_GetById")]
   [ProducesResponseType(typeof(CarDto), StatusCodes.Status200OK)]
   [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
   public async Task<ActionResult<CarDto>> GetByIdAsync(Guid id, CancellationToken ct) {
      var result = await readModel.FindByIdAsync(id, ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpPost(Name = "Cars_Create")]
   [Consumes("application/json")]
   [ProducesResponseType(typeof(CarDto), StatusCodes.Status201Created)]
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
         result.Value
      );
   }

   [HttpPut("{id:guid}", Name = "Cars_Update")]
   [Consumes("application/json")]
   [ProducesResponseType(typeof(CarDto), StatusCodes.Status200OK)]
   public async Task<ActionResult<CarDto>> UpdateAsync(
      Guid id,
      [FromBody] CarDto dto,
      CancellationToken ct
   ) {
      var result = await useCases.UpdateAsync(id, dto, ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpDelete("{id:guid}", Name = "Cars_Delete")]
   [ProducesResponseType(StatusCodes.Status204NoContent)]
   public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken ct) {
      var result = await useCases.DeleteAsync(id, ImageBaseUrl(), ct);
      return result.IsSuccess ? NoContent() : ToError(result.Error.Status, result.Error);
   }

   private string ImageBaseUrl() {
      var version = RouteData.Values["version"]?.ToString() ?? "1";
      return $"{Request.Scheme}://{Request.Host}{Request.PathBase}" +
         $"/usedcarsapi/v{version}/images";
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
 * - Fahrzeugdaten bleiben JSON; ImageUrls werden nur über Bildendpunkte verändert.
 * - Route-Ids bestimmen die Ressource und nicht eine möglicherweise abweichende Body-Id.
 */
