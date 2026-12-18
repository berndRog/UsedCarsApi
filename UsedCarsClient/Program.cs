using System.Text.Json;
using UsedCarsClient.Api.Clients;
using UsedCarsClient.Api.Contracts;
using UsedCarsClient.Seed;
using UsedCarsClient.Ui.Pages.Common;

namespace UsedCarsClient;

public class Program {
   public static async Task Main(string[] args) {
      var builder = WebApplication.CreateBuilder(args);

      // Razor components with interactive server rendering. The C# code of
      // the pages runs on this server, the browser only shows the result.
      builder.Services
         .AddRazorComponents()
         .AddInteractiveServerComponents();

      // One JSON setup for all clients: camelCase like the API.
      builder.Services.AddSingleton(new JsonSerializerOptions(JsonSerializerDefaults.Web));

      // Typed HTTP clients. Each one gets an HttpClient with the API address.
      var baseUrl = builder.Configuration["UsedCarsApi:BaseUrl"]
         ?? throw new InvalidOperationException("Missing configuration: UsedCarsApi:BaseUrl");
      void UseApi(HttpClient client) => client.BaseAddress = new Uri(baseUrl);
      builder.Services.AddHttpClient<IPersonClient, PersonClient>(UseApi);
      builder.Services.AddHttpClient<ICarClient, CarClient>(UseApi);
      builder.Services.AddHttpClient<ITDriveClient, TDriveClient>(UseApi);
      builder.Services.AddHttpClient<IImageClient, ImageClient>(UseApi);

      // Scoped means one instance per browser tab, so a message survives
      // the navigation from the form back to the list.
      builder.Services.AddScoped<PageMessage>();
      builder.Services.AddScoped<SeedService>();

      var app = builder.Build();

      // Only HTTP: images come from the API over HTTP. An HTTPS page could
      // block them as mixed content.
      // An unknown address like /xyz shows our page "not found" with the menu.
      // The HTTP status stays 404.
      app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
      app.UseAntiforgery();
      app.MapStaticAssets();
      app.MapRazorComponents<App>()
         .AddInteractiveServerRenderMode();

      await app.RunAsync();
   }
}

/*
 * Lernziele und Didaktik
 * ----------------------
 * - Program.cs ist der Composition Root des Clients: Hier werden Dienste
 *   registriert und die Anwendung zusammengesetzt.
 * - AddHttpClient<IPersonClient, PersonClient> registriert einen typisierten
 *   HTTP-Client. Die Seite fordert nur das Interface an.
 * - Die Adresse der API steht in appsettings.json und nicht im Code.
 * - MapStaticAssets liefert wwwroot aus, zum Beispiel Bootstrap und app.css.
 * - Der Client greift nie direkt auf die Datenbank zu. Alle Daten laufen über
 *   die HTTP-Schnittstelle der UsedCarsApi.
 */
