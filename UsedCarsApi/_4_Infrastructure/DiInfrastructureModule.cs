using Microsoft.EntityFrameworkCore;
using UsedCarsApi._2_BuildingBlocks._1_Ports;
using UsedCarsApi._3_Core.Images._1_Ports;
using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.People._1_Ports;
using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._4_Infrastructure.Persistence.Cars;
using UsedCarsApi._4_Infrastructure.Persistence.Database;
using UsedCarsApi._4_Infrastructure.Persistence.People;
using UsedCarsApi._4_Infrastructure.Persistence.TDrives;
using UsedCarsApi._4_Infrastructure.Time;
using UsedCarsApi._4_Infrastructure.Storage;

namespace UsedCarsApi._4_Infrastructure;

public static class DiInfrastructureModule {
   public static IServiceCollection AddInfrastructureModule(
      this IServiceCollection services,
      IConfiguration configuration
   ) {
      // Read the SQLite connection string from configuration and keep a useful
      // local fallback for the teaching project.
      var connectionString = configuration.GetConnectionString("UsedCarsDb")
         ?? "Data Source=UsedCarsApi.db";

      // One scoped DbContext coordinates People, Cars and TDrives per request.
      services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

      // Bind Core persistence ports to their EF Core implementations.
      services.AddScoped<IPersonDbContext, PersonDbContextEf>();
      services.AddScoped<IPersonRepository, PersonRepositoryEf>();
      services.AddScoped<IPersonReadModel, PersonReadModelEf>();
      services.AddScoped<ICarDbContext, CarDbContextEf>();
      services.AddScoped<ICarRepository, CarRepositoryEf>();
      services.AddScoped<ICarReadModel, CarReadModelEf>();
      services.AddScoped<ITDriveDbContext, TDriveDbContextEf>();
      services.AddScoped<ITDriveRepository, TDriveRepositoryEf>();
      services.AddScoped<ITDriveReadModel, TDriveReadModelEf>();
      services.AddScoped<IUnitOfWork, UnitOfWorkEf>();
      services.AddSingleton<IClock, SystemClock>();

      services.Configure<ImageStorageOptions>(
         configuration.GetSection("ImageStorage")
      );
      services.AddSingleton<IImageFileStorage, ImageFileStorageFs>();

      return services;
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Dependency Injection verbindet abstrakte Ports aus dem Core mit konkreten
 *   Infrastrukturklassen.
 * - People, Cars und TDrives werden mit SQLite/EF Core gespeichert.
 * - Bildreferenzen liegen in SQLite, Bildbytes dagegen im Dateisystem.
 * - Der Core kennt weder SQLite noch konkrete Datei-I/O-Klassen.
 */
