using Microsoft.EntityFrameworkCore;
using UsedCarsApi._2_BuildingBlocks;
using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._3_Core.TDrives._2_Application.Dtos;
using UsedCarsApi._3_Core.TDrives._2_Application.Mappings;
using UsedCarsApi._3_Core.TDrives._3_Domain.Errors;

namespace UsedCarsApi._4_Infrastructure.Persistence.TDrives;

internal sealed class TDriveReadModelEf(
   ITDriveDbContext dbContext
) : ITDriveReadModel {
   public async Task<Result<IReadOnlyList<TDriveDto>>> SelectAllAsync(CancellationToken ct) =>
      Result<IReadOnlyList<TDriveDto>>.Success(
         (await dbContext.TDrives.AsNoTracking()
            .OrderBy(tDrive => tDrive.IsCompleted)
            .ThenBy(tDrive => tDrive.Start).ToListAsync(ct))
         .Select(tDrive => tDrive.ToTDriveDto()).ToList()
      );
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
