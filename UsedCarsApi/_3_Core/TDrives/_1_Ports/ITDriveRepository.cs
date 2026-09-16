using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;

namespace UsedCarsApi._3_Core.TDrives._1_Ports;

public interface ITDriveRepository {
   Task<TDrive?> FindByIdAsync(Guid id, CancellationToken ct);
   Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct);
   Task<bool> ExistsDuplicateAsync(
      Guid personId,
      Guid carId,
      DateTime start,
      Guid? exceptId,
      CancellationToken ct
   );
   Task<bool> ExistsByPersonIdAsync(Guid personId, CancellationToken ct);
   Task<bool> ExistsByCarIdAsync(Guid carId, CancellationToken ct);
   void Add(TDrive tDrive);
   void Remove(TDrive tDrive);
}
