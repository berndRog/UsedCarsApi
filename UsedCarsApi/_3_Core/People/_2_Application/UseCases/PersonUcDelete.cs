using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._3_Core.People._1_Ports;
using UsedCarsApi._3_Core.People._3_Domain.Errors;
using UsedCarsApi._3_Core.Images._1_Ports;
using UsedCarsApi._3_Core.Images._2_Application.Utils;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.TDrives._1_Ports;

namespace UsedCarsApi._3_Core.People._2_Application.UseCases;

public sealed class PersonUcDelete(
   IPersonRepository repository,
   ICarRepository carRepository,
   ITDriveRepository tDriveRepository,
   IImageUseCases imageUseCases,
   IUnitOfWork unitOfWork,
   ILogger<PersonUcDelete> logger
) {
   public async Task<Result> ExecuteAsync(
      Guid id,
      string imageBaseUrl,
      CancellationToken ct
   ) {
      var person = await repository.FindByIdAsync(id, ct);
      if (person is null)
         return Result.Failure(PersonErrors.PersonNotFound);
      if (await carRepository.ExistsByPersonIdAsync(id, ct) ||
          await tDriveRepository.ExistsByPersonIdAsync(id, ct))
         return Result.Failure(PersonErrors.HasRelations);

      var imageUrl = person.ImageUrl;
      repository.Remove(person);
      var rows = await unitOfWork.SaveAllChangesAsync(nameof(PersonUcDelete), ct);

      logger.LogInformation(
         "Person deleted: personId={PersonId} rows={Rows}",
         id,
         rows
      );

      if (ImageReference.TryGetManagedFileName(
             imageUrl, imageBaseUrl, out var fileName)) {
         var resultDelete = await imageUseCases.DeleteAsync(
            fileName, CancellationToken.None
         );
         if (resultDelete.IsFailure)
            logger.LogWarning(
               "Could not delete image {FileName}: {ErrorCode}",
               fileName,
               resultDelete.Error.Code
            );
      }

      return Result.Success();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Der Person-Datensatz wird zuerst aus der Datenbank entfernt.
 * - Eine danach nicht mehr referenzierte Bilddatei wird bestmöglich bereinigt.
 */
