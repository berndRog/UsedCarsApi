using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using UsedCarsApi._1_Web.Common;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Enums;
using UsedCarsApi._2_BuildingBlocks._3_Domain.Errors;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.Images._2_Application.Dtos;

namespace UsedCarsApi._1_Web.Controllers;

[ApiVersion("1.0")]
[Route("usedcarsapi/v{version:apiVersion}/cars/{id:guid}/images")]
[ApiController]
public sealed class CarImagesController(
   ICarImageUseCases useCases
) : ControllerBase {
   [HttpPost(Name = "CarImages_Upload")]
   [Consumes("multipart/form-data")]
   [ProducesResponseType(typeof(CarDto), StatusCodes.Status200OK)]
   public async Task<ActionResult<CarDto>> UploadAsync(
      Guid id,
      IFormFile file,
      CancellationToken ct
   ) {
      await using var stream = file.OpenReadStream();
      var upload = new ImageUpload(stream, file.FileName, file.ContentType, file.Length);
      var result = await useCases.UploadAsync(id, upload, ImageBaseUrl(), ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
   }

   [HttpDelete("{fileName}", Name = "CarImages_Delete")]
   [ProducesResponseType(typeof(CarDto), StatusCodes.Status200OK)]
   public async Task<ActionResult<CarDto>> DeleteAsync(
      Guid id,
      string fileName,
      CancellationToken ct
   ) {
      var result = await useCases.DeleteAsync(id, fileName, ImageBaseUrl(), ct);
      return result.IsSuccess ? Ok(result.Value) : ToError(result.Error.Status, result.Error);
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
         WebErrorStatus.InternalServerError =>
            StatusCode(StatusCodes.Status500InternalServerError, problem),
         _ => BadRequest(problem)
      };
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Jeder Upload ergänzt genau ein Fahrzeugbild und liefert die neue CarDto.
 * - Ein Bild wird über den serverseitig erzeugten Dateinamen gezielt entfernt.
 */
