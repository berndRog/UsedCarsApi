using Microsoft.EntityFrameworkCore;
using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;
using UsedCarsApi._3_Core.TDrives._2_Application.Mappings;
using UsedCarsApi._3_Core.TDrives._3_Domain.Errors;
using UsedCarsApi._4_Infrastructure.Persistence.Database;

namespace UsedCarsApi._4_Infrastructure.Persistence.TDrives;

internal sealed class TDriveReadModelEf(
   AppDbContext dbContext
) : ITDriveReadModel {
   public async Task<Result<IReadOnlyList<TDriveDto>>> SelectAllAsync(CancellationToken ct) =>
      Result<IReadOnlyList<TDriveDto>>.Success(
         (await dbContext.TDrives.AsNoTracking()
            .OrderBy(tDrive => tDrive.IsCompleted)
            .ThenBy(tDrive => tDrive.Start).ToListAsync(ct))
         .Select(tDrive => tDrive.ToTDriveDto()).ToList()
      );

   // One SQL statement with two JOINs. Both foreign keys are required,
   // so an inner JOIN keeps every test drive.
   public async Task<Result<IReadOnlyList<TDriveListItemDto>>> SelectListItemsAsync(
      CancellationToken ct
   ) {
      var items = await (
         from tDrive in dbContext.TDrives.AsNoTracking()
         join person in dbContext.People on tDrive.PersonId equals person.Id
         join car in dbContext.Cars on tDrive.CarId equals car.Id
         orderby tDrive.IsCompleted, tDrive.Start
         select new TDriveListItemDto(
            tDrive.Id,
            person.FirstName + " " + person.LastName,
            car.Manufacturer + " " + car.Model,
            tDrive.Start,
            tDrive.IsCompleted
         )
      ).ToListAsync(ct);
      return Result<IReadOnlyList<TDriveListItemDto>>.Success(items);
   }

   public async Task<Result<int>> CountAsync(CancellationToken ct) =>
      Result<int>.Success(await dbContext.TDrives.CountAsync(ct));
   public async Task<Result<TDriveDto>> FindByIdAsync(Guid id, CancellationToken ct) {
      var tDrive = await dbContext.TDrives.AsNoTracking()
         .SingleOrDefaultAsync(item => item.Id == id, ct);
      return tDrive is null
         ? Result<TDriveDto>.Failure(TDriveErrors.TDriveNotFound)
         : Result<TDriveDto>.Success(tDrive.ToTDriveDto());
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Die Liste der Probefahrten zeigt Fahrer und Auto. Zwei JOINs holen beide
 *   Namen in einem SQL-Befehl.
 * - Beide Fremdschlüssel sind Pflichtfelder. Deshalb genügt ein JOIN ohne LEFT.
 * - Offene Probefahrten stehen vorn, danach sortiert nach Beginn.
 */
