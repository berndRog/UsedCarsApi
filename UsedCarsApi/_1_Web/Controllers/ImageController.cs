using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using UsedCarsApi._1_Web.Common;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;
using UsedCarsApi._3_Core.Images._1_Ports;

namespace UsedCarsApi._1_Web.Controllers;

/// <summary>Returns image files stored by the API.</summary>
[ApiVersion("1.0")]
[Route("usedcarsapi/v{version:apiVersion}/images")]
[ApiController]
public sealed class ImageController(
   IImageUseCases useCases
) : ControllerBase {

   /// <summary>Downloads a stored image file.</summary>
   /// <response code="200">The image is returned as binary content.</response>
   /// <response code="404">The image does not exist.</response>
   [HttpGet("{fileName}", Name = "Images_GetByFileName")]
   [ProducesResponseType(StatusCodes.Status200OK)]
   [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
   public async Task<IActionResult> GetByFileNameAsync(
      [FromRoute] string fileName,
      CancellationToken ct
   ) {
      var result = await useCases.OpenAsync(fileName, ct);
      if (result.IsSuccess)
         return File(
            result.Value.Stream,
            result.Value.ContentType,
            enableRangeProcessing: true
         );

      return ToError(result.Error.Status, result.Error);
   }

   private ObjectResult ToError(
      WebErrorStatus status,
      DomainError error
   ) {
      var problem = DomainProblemDetailsFactory.FromDomainError(error, HttpContext);
      return status switch {
         WebErrorStatus.NotFound => NotFound(problem),
         WebErrorStatus.InternalServerError =>
            StatusCode(StatusCodes.Status500InternalServerError, problem),
         _ => BadRequest(problem)
      };
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - GET /images/{fileName} ist die öffentliche Leseadresse für Coil.
 * - Upload und Delete bleiben an die zugehörige Person bzw. das Car gebunden.
 * - Binärdaten werden als Stream übertragen und nicht vollständig gepuffert.
 */
