using Microsoft.EntityFrameworkCore;
using UsedCarsApi._3_Core.Cars._3_Domain.Entities;

namespace UsedCarsApi._3_Core.Cars._1_Ports;

public interface ICarDbContext {
   DbSet<Car> Cars { get; }
   DbSet<CarImage> CarImages { get; }
}
