using UsedCarsApi._3_Core.Images._1_Ports;
using UsedCarsApi._3_Core.Images._2_Application.UseCases;
using UsedCarsApi._3_Core.Images._2_Application.Utils;

namespace UsedCarsApi.Configure;

public static class DiImages {
   public static IServiceCollection AddImagesModule(
      this IServiceCollection services
   ) {
      // Register the image application facade and its focused operations.
      services.AddScoped<IImageUseCases, ImageUseCases>();
      services.AddScoped<ImageUcCreate>();
      services.AddScoped<ImageUcOpen>();

      // People and Cars both check image URLs with this helper.
      services.AddScoped<ImageReference>();
      return services;
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Das Images-Modul kennt nur UseCases und Ports.
 * - Ob Bilder als Dateien, in Cloud Storage oder anders gespeichert werden,
 *   entscheidet erst die Infrastructure-Schicht.
 * - ImageReference gehört zu den Bildern und wird von People und Cars genutzt.
 */
