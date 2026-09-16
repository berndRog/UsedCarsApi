using Microsoft.EntityFrameworkCore;
using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;

namespace UsedCarsApi._4_Infrastructure.Persistence.TDrives;

internal sealed class TDriveRepositoryEf(
   ITDriveDbContext dbContext
) : ITDriveRepository {
   public Task<TDrive?> FindByIdAsync(Guid id, CancellationToken ct) =>
      dbContext.TDrives.SingleOrDefaultAsync(tDrive => tDrive.Id == id, ct);
   public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct) =>
      dbContext.TDrives.AnyAsync(tDrive => tDrive.Id == id, ct);
   public Task<bool> ExistsByPersonIdAsync(Guid personId, CancellationToken ct) =>
      dbContext.TDrives.AnyAsync(tDrive => tDrive.PersonId == personId, ct);
   public Task<bool> ExistsByCarIdAsync(Guid carId, CancellationToken ct) =>
      dbContext.TDrives.AnyAsync(tDrive => tDrive.CarId == carId, ct);
   public Task<bool> ExistsDuplicateAsync(
      Guid personId,
      Guid carId,
      DateTime start,
      Guid? exceptId,
      CancellationToken ct
   ) => dbContext.TDrives.AnyAsync(tDrive =>
      tDrive.PersonId == personId && tDrive.CarId == carId &&
      tDrive.Start == start && (!exceptId.HasValue || tDrive.Id != exceptId.Value), ct);
   public void Add(TDrive tDrive) => dbContext.TDrives.Add(tDrive);
   public void Remove(TDrive tDrive) => dbContext.TDrives.Remove(tDrive);
}
