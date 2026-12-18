using Microsoft.EntityFrameworkCore;
using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._2_Application.Dtos;
using UsedCarsApi._3_Core.Cars._2_Application.Mappings;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;
using UsedCarsApi._3_Core.Cars._3_Domain.Errors;
using UsedCarsApi._4_Infrastructure.Persistence.Database;

namespace UsedCarsApi._4_Infrastructure.Persistence.Cars;

internal sealed class CarReadModelEf(
   AppDbContext dbContext
) : ICarReadModel {
   public async Task<Result<IReadOnlyList<CarDto>>> SelectAllAsync(CancellationToken ct) =>
      Result<IReadOnlyList<CarDto>>.Success(
         (await Query().OrderBy(car => car.Manufacturer)
            .ThenBy(car => car.Model).ToListAsync(ct))
         .Select(car => car.ToCarDto()).ToList()
      );

   // One SQL statement: Car LEFT JOIN Person, the first image as a subquery.
   // FullName and DisplayName are not mapped, so the columns are joined here.
   public async Task<Result<IReadOnlyList<CarListItemDto>>> SelectListItemsAsync(
      CancellationToken ct
   ) {
      var items = await (
         from car in dbContext.Cars.AsNoTracking()
         join person in dbContext.People on car.PersonId equals person.Id into sellers
         from seller in sellers.DefaultIfEmpty()
         orderby car.Manufacturer, car.Model
         select new CarListItemDto(
            car.Id,
            car.Manufacturer + " " + car.Model,
            car.Images
               .OrderBy(image => image.Position)
               .Select(image => image.ImageUrl)
               .FirstOrDefault(),
            car.Price,
            seller == null ? null : seller.FirstName + " " + seller.LastName
         )
      ).ToListAsync(ct);
      return Result<IReadOnlyList<CarListItemDto>>.Success(items);
   }

   public async Task<Result<int>> CountAsync(CancellationToken ct) =>
      Result<int>.Success(await dbContext.Cars.CountAsync(ct));

   public async Task<Result<CarDto>> FindByIdAsync(Guid id, CancellationToken ct) {
      var car = await Query().SingleOrDefaultAsync(item => item.Id == id, ct);
      return car is null
         ? Result<CarDto>.Failure(CarErrors.CarNotFound)
         : Result<CarDto>.Success(car.ToCarDto());
   }

   public async Task<Result<IReadOnlyList<CarDto>>> FindByPersonIdAsync(
      Guid personId,
      CancellationToken ct
   ) => Result<IReadOnlyList<CarDto>>.Success(
      (await Query().Where(car => car.PersonId == personId)
         .OrderBy(car => car.Manufacturer).ThenBy(car => car.Model)
         .ToListAsync(ct))
      .Select(car => car.ToCarDto()).ToList()
   );

   public async Task<Result<IReadOnlyList<CarDto>>> FindTestDriveCarsByPersonIdAsync(
      Guid personId,
      CancellationToken ct
   ) => Result<IReadOnlyList<CarDto>>.Success(
      (await Query().Where(car => dbContext.TDrives.Any(tDrive =>
            tDrive.PersonId == personId && tDrive.CarId == car.Id))
         .OrderBy(car => car.Manufacturer).ThenBy(car => car.Model)
         .ToListAsync(ct))
      .Select(car => car.ToCarDto()).ToList()
   );

   private IQueryable<Car> Query() =>
      dbContext.Cars.AsNoTracking().Include(car => car.Images);
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Die Liste der Autos zeigt den Namen des Verkäufers. Er steht in einer
 *   anderen Tabelle. Ein JOIN holt beides in einem SQL-Befehl.
 * - Ohne JOIN müsste der Server oder der Client für jedes Auto eine
 *   weitere Abfrage senden.
 * - Ein LEFT JOIN behält jedes Auto. Fehlt der Verkäufer, ist sein Name null.
 * - Das Hauptbild ist das Bild mit der kleinsten Position.
 */
