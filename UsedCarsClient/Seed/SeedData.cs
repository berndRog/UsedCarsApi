using UsedCarsClient.Api.Dtos;
using UsedCarsClient.Core;

namespace UsedCarsClient.Seed;

// Fixed ids, names and values, so every run creates the same data.
// Only the test drives depend on the current day.
// Image values are file names in Seed/Images. SeedService replaces them by URLs.
public static class SeedData {
   private static readonly string[] FirstNames = [
      "Arne", "Berta", "Cord", "Dagmar", "Ernst", "Frieda", "Günter", "Hanna",
      "Ingo", "Johanna", "Klaus", "Luise", "Martin", "Nadja", "Otto", "Patrizia",
      "Quirin", "Rebecca", "Stefan", "Tanja", "Uwe", "Veronika", "Walter", "Xenia",
      "Yannick", "Zwantje"
   ];

   private static readonly string[] LastNames = [
      "Arndt", "Bauer", "Conrad", "Diehl", "Engel", "Fischer", "Graf", "Hoffmann",
      "Imhoff", "Jung", "Klein", "Lang", "Meier", "Neumann", "Olbrich", "Peters",
      "Quart", "Richter", "Schmidt", "Thormann", "Ulrich", "Vogel", "Wagner", "Xander",
      "Yakov", "Zander"
   ];

   private static readonly string[] EmailProviders = [
      "gmail.com", "icloud.com", "outlook.com", "yahoo.com", "t-online.de",
      "gmx.de", "freenet.de", "mailbox.org", "yahoo.com", "web.de"
   ];

   private static readonly Guid Arne = PersonId(1);
   private static readonly Guid Berta = PersonId(2);
   private static readonly Guid Cord = PersonId(3);
   private static readonly Guid Dagmar = PersonId(4);
   private static readonly Guid Frieda = PersonId(6);
   private static readonly Guid Hanna = PersonId(8);

   private static readonly Guid Fiat = CarId(1);
   private static readonly Guid Golf = CarId(2);
   private static readonly Guid Mokka = CarId(3);
   private static readonly Guid Seat = CarId(4);
   private static readonly Guid Captur = CarId(5);
   private static readonly Guid E308 = CarId(6);
   private static readonly Guid Scala = CarId(7);

   // Persons alternate: man_01, woman_01, man_02, ...
   public static IReadOnlyList<PersonDto> People { get; } = FirstNames
      .Select((firstName, index) => {
         var lastName = LastNames[index];
         var number = index / 2 + 1;
         var image = index % 2 == 0 ? $"man_{number:00}.png" : $"woman_{number:00}.png";
         return new PersonDto(
            PersonId(index + 1),
            firstName,
            lastName,
            $"{Ascii(firstName)}.{Ascii(lastName)}@{EmailProviders[index % EmailProviders.Length]}",
            // Fixed numbers instead of random ones, so every run is the same.
            $"030 {1234500 + index}",
            image
         );
      })
      .ToList();

   public static IReadOnlyList<CarDto> Cars { get; } = [
      new(Fiat, "Fiat", "500", 18_900, Images("car_fiat_500.png", 5), Arne),
      new(Golf, "Volkswagen", "Golf 8", 18_900, Images("car_vw_golf.png", 7), Arne),
      new(Mokka, "Opel", "Mokka-E", 20_500, Images("car_opel_mokka.png", 5), Berta),
      new(Seat, "Seat", "Ibiza TSI", 28_500, Images("car_seat_ibiza_2025.png", 4), Cord),
      new(Captur, "Renault", "CAPTUR E-Tech", 32_500, Images("car_renault_captur.png", 8), Dagmar),
      new(E308, "Peugeot", "E308", 35_500, Images("car_peugot_e308.png", 5), Dagmar),
      new(Scala, "Skoda", "Scala TSI", 35_500, Images("car_skoda_scala.png", 4), Dagmar)
   ];

   // Relative to the current day, because the server rejects planned drives
   // in the past. Time and zone are parameters, so tests do not need the clock.
   public static IReadOnlyList<TDriveDto> TDrives(DateTime utcNow, TimeZoneInfo zone) {
      var today = LocalTime.ToLocal(utcNow, zone).Date;
      // These times exist every day, the missing hour in spring is at night.
      DateTime Start(int days, int hour, int minute) =>
         LocalTime.ToUtc(today.AddDays(days).AddHours(hour).AddMinutes(minute), zone)!.Value;

      return [
         new(Guid.Parse("50df1fbc-c915-4ce4-8d3e-168fe3013e03"), Frieda, Fiat, Start(1, 10, 0), false),
         new(Guid.Parse("50df1fbc-c915-4ce4-8d3e-168fe3013e04"), Frieda, Golf, Start(2, 14, 30), false),
         new(Guid.Parse("50df1fbc-c915-4ce4-8d3e-168fe3013e05"), Hanna, Fiat, Start(-1, 16, 0), true)
      ];
   }

   // Every car image list: the car photo, then digit_2, digit_3, ...
   private static List<string> Images(string carImage, int count) =>
      [carImage, .. Enumerable.Range(2, count - 1).Select(digit => $"digit_{digit}.png")];

   private static Guid PersonId(int number) => Guid.Parse($"{number:00}000000-0000-0000-0000-000000000000");

   private static Guid CarId(int number) => Guid.Parse($"00000000-{number:00}00-0000-0000-000000000000");

   // E-mail addresses use ASCII only: lower case, ü becomes ue.
   private static string Ascii(string name) => name.ToLowerInvariant()
      .Replace("ä", "ae").Replace("ö", "oe").Replace("ü", "ue").Replace("ß", "ss");
}
