using UsedCarsApi._3_Core.TDrives._1_Ports;
using UsedCarsApi._3_Core.TDrives._2_Application.UseCases;

namespace UsedCarsApi.Configure;

public static class DiTDrives {
   public static IServiceCollection AddTDrivesModule(this IServiceCollection services) {
      services.AddScoped<ITDriveUseCases, TDriveUseCases>();
      return services;
   }
}
