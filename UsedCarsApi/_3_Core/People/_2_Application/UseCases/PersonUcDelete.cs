using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._3_Core.People._1_Ports;
using UsedCarsApi._3_Core.People._3_Domain.Errors;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.TDrives._1_Ports;

namespace UsedCarsApi._3_Core.People._2_Application.UseCases;

public sealed class PersonUcDelete(
   IPersonRepository repository,
   ICarRepository carRepository,
   ITDriveRepository tDriveRepository,
   IUnitOfWork unitOfWork,
   ILogger<PersonUcDelete> logger
) {
   public async Task<Result> ExecuteAsync(
      Guid id,
      CancellationToken ct
   ) {
      var person = await repository.FindByIdAsync(id, ct);
      if (person is null)
         return Result.Failure(PersonErrors.PersonNotFound);
      if (await carRepository.ExistsByPersonIdAsync(id, ct) ||
          await tDriveRepository.ExistsByPersonIdAsync(id, ct))
         return Result.Failure(PersonErrors.HasRelations);

      repository.Remove(person);
      var rows = await unitOfWork.SaveAllChangesAsync(nameof(PersonUcDelete), ct);

      logger.LogInformation(
         "Person deleted: personId={PersonId} rows={Rows}",
         id,
         rows
      );

      return Result.Success();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Eine Person mit Autos oder Probefahrten wird nicht gelöscht.
 * - Die Bilddatei bleibt liegen. So bleibt das Beispiel einfach.
 * - Das Aufräumen wäre ein eigener Use Case.
 */
