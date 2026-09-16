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
