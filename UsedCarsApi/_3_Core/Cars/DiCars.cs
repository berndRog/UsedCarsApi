using UsedCarsApi._3_Core.Cars._1_Ports;
using UsedCarsApi._3_Core.Cars._2_Application.UseCases;

namespace UsedCarsApi.Configure;

public static class DiCars {
   public static IServiceCollection AddCarsModule(this IServiceCollection services) {
      services.AddScoped<ICarUseCases, CarUseCases>();
      services.AddScoped<ICarImageUseCases, CarImageUseCases>();
      return services;
   }
}
