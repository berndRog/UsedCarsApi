using UsedCarsApi._3_Core.Cars._3_Domain.Entities;

namespace UsedCarsApi._3_Core.Cars._1_Ports;

public interface ICarRepository {
   Task<Car?> FindByIdAsync(Guid id, CancellationToken ct);
   Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct);
   Task<bool> ExistsByPersonIdAsync(Guid personId, CancellationToken ct);
   void Add(Car car);
   void Remove(Car car);
}
