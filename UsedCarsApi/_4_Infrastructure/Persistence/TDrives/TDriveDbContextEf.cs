using Microsoft.EntityFrameworkCore;
using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;
using UsedCarsApi._4_Infrastructure.Persistence.Database;

namespace UsedCarsApi._4_Infrastructure.Persistence.TDrives;

internal sealed class TDriveDbContextEf(
   AppDbContext dbContext
) : ITDriveDbContext {
   public DbSet<TDrive> TDrives => dbContext.TDrives;
}
