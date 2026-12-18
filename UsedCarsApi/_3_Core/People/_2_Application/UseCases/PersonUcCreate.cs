using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._2_BuildingBlocks._3_Domain.ValueObjects;
using UsedCarsApi._3_Core.People._1_Ports;
using UsedCarsApi._3_Core.People._2_Application.Dtos;
using UsedCarsApi._3_Core.People._3_Domain.Entities;
using UsedCarsApi._3_Core.People._3_Domain.Errors;
using UsedCarsApi._3_Core.People._2_Application.Mappings;
using UsedCarsApi._3_Core.Images._2_Application.Utils;

namespace UsedCarsApi._3_Core.People._2_Application.UseCases;

public sealed class PersonUcCreate(
   IPersonRepository repository,
   IUnitOfWork unitOfWork,
   IClock clock,
   ImageReference imageReference,
   ILogger<PersonUcCreate> logger
) {
   public async Task<Result<PersonDto>> ExecuteAsync(
      PersonDto dto,
      CancellationToken ct
   ) {
      // The client normally supplies the UUID. Empty keeps the endpoint
      // usable for clients that send no UUID and lets the server generate one.
      var id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id;

      if (await repository.ExistsByIdAsync(id, ct))
         return Result<PersonDto>.Failure(PersonErrors.IdAlreadyExists);

      EmailVo? emailVo = null;
      if (!string.IsNullOrWhiteSpace(dto.Email)) {
         var resultEmail = EmailVo.Create(dto.Email);
         if (resultEmail.IsFailure)
            return Result<PersonDto>.Failure(resultEmail.Error);
         emailVo = resultEmail.Value;
      }

      PhoneVo? phoneVo = null;
      if (!string.IsNullOrWhiteSpace(dto.Phone)) {
         var resultPhone = PhoneVo.Create(dto.Phone);
         if (resultPhone.IsFailure)
            return Result<PersonDto>.Failure(resultPhone.Error);
         phoneVo = resultPhone.Value;
      }

      var imagePath = imageReference.Resolve(dto.ImageUrl, PersonErrors.ImageUrlInvalid);
      if (imagePath.IsFailure)
         return Result<PersonDto>.Failure(imagePath.Error);

      var resultPerson = Person.Create(
         id,
         dto.FirstName,
         dto.LastName,
         emailVo,
         phoneVo,
         imagePath.Value,
         clock.UtcNow
      );
      if (resultPerson.IsFailure)
         return Result<PersonDto>.Failure(resultPerson.Error);

      var person = resultPerson.Value;
      repository.Add(person);
      var rows = await unitOfWork.SaveAllChangesAsync(nameof(PersonUcCreate), ct);

      logger.LogInformation(
         "Person created: personId={PersonId} rows={Rows}",
         person.Id,
         rows
      );

      return Result<PersonDto>.Success(person.ToPersonDto());
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Create prüft die Id, erzeugt eine gültige Domain-Entität und speichert sie.
 * - Eine Bildreferenz wird vor dem Anlegen geprüft und als Pfad gespeichert.
 */
