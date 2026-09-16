using UsedCarsApi._4_Infrastructure;
using UsedCarsApi.Configure;

namespace UsedCarsApi;

public class Program {
   public static async Task Main(string[] args) {
      // Create the ASP.NET Core application builder and load configuration,
      // logging and environment information.
      var builder = WebApplication.CreateBuilder(args);

      // Register the HTTP layer first. Controllers translate HTTP requests
      // into calls to the application layer.
      builder.Services.AddControllers();

      // Register the application modules.
      builder.Services.AddPeopleModule();
      builder.Services.AddCarsModule();
      builder.Services.AddTDrivesModule();
      builder.Services.AddImagesModule();

      // Register database and file-storage implementations.
      builder.Services.AddInfrastructureModule(builder.Configuration);

      // Add URL-segment API versioning and Swagger/OpenAPI support.
      builder.Services.AddApiVersioningForUsedCarsApi();
      builder.Services.AddSwaggerForUsedCarsApi();

      // Build the dependency injection container and HTTP pipeline.
      var app = builder.Build();

      // Expose Swagger only while developing the API.
      if (app.Environment.IsDevelopment()) {
         app.UseDeveloperExceptionPage();
         app.UseSwagger();
         app.UseSwaggerUI(options => {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "UsedCarsApi v1");
            options.RoutePrefix = "swagger";
         });
      }

      // Create the empty Used Cars database if necessary.
      await app.Services.InitializeDatabaseAsync();

      // Map attribute-routed controllers and start processing HTTP requests.
      app.MapControllers();
      await app.RunAsync();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Program.cs zeigt den Composition Root der WebAPI: Hier werden alle Module
 *   registriert und anschließend zur laufenden Anwendung zusammengesetzt.
 * - Die Reihenfolge macht die Schichten sichtbar: Web -> Core -> Infrastructure.
 * - People, Cars, TDrives und Images bleiben getrennte Ressourcen.
 * - Nur Bild-Uploads verwenden Multipart; Fachdaten bleiben JSON.
 * - Swagger wird nur für die Entwicklungsumgebung aktiviert.
 */
