using Microsoft.EntityFrameworkCore;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;
using UsedCarsApi._4_Infrastructure.Persistence.Database;

namespace UsedCarsApi._4_Infrastructure.Persistence.Cars;

internal sealed class CarDbContextEf(
   AppDbContext dbContext
) : ICarDbContext {
   public DbSet<Car> Cars => dbContext.Cars;
   public DbSet<CarImage> CarImages => dbContext.CarImages;
}
