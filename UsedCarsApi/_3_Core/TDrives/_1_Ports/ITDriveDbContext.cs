using Microsoft.EntityFrameworkCore;
using UsedCarsApi._3_Core.TDrives._3_Domain.Entities;

namespace UsedCarsApi._3_Core.TDrives._1_Ports;

public interface ITDriveDbContext {
   DbSet<TDrive> TDrives { get; }
}
