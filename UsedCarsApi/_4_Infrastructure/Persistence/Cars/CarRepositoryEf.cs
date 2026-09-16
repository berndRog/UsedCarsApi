using Microsoft.EntityFrameworkCore;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;

namespace UsedCarsApi._4_Infrastructure.Persistence.Cars;

internal sealed class CarRepositoryEf(
   ICarDbContext dbContext
) : ICarRepository {
   public Task<Car?> FindByIdAsync(Guid id, CancellationToken ct) =>
      dbContext.Cars.Include(car => car.Images)
         .SingleOrDefaultAsync(car => car.Id == id, ct);

   public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct) =>
      dbContext.Cars.AnyAsync(car => car.Id == id, ct);
   public Task<bool> ExistsByPersonIdAsync(Guid personId, CancellationToken ct) =>
      dbContext.Cars.AnyAsync(car => car.PersonId == personId, ct);

   public void Add(Car car) => dbContext.Cars.Add(car);
   public void Remove(Car car) => dbContext.Cars.Remove(car);
}
