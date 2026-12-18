using AwesomeAssertions;
using UsedCarsClient.Core;

namespace UsedCarsClientTest.Ui;

// Berlin as a fixed zone, independent of the test machine.
public sealed class LocalTimeT {
   private static readonly TimeZoneInfo Berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

   [Fact]
   public void SummerTime_isUtcPlus2() {
      var utc = new DateTime(2026, 10, 20, 15, 31, 0, DateTimeKind.Utc);

      LocalTime.Text(utc, Berlin).Should().Be("20.10.2026 17:31");
      LocalTime.ToUtc(new DateTime(2026, 10, 20, 17, 31, 0), Berlin).Should().Be(utc);
   }

   [Fact]
   public void WinterTime_isUtcPlus1() {
      var utc = new DateTime(2026, 12, 17, 14, 0, 0, DateTimeKind.Utc);

      LocalTime.Text(utc, Berlin).Should().Be("17.12.2026 15:00");
      LocalTime.ToUtc(new DateTime(2026, 12, 17, 15, 0, 0), Berlin).Should().Be(utc);
   }

   [Fact]
   public void MissingHour_isNull() {
      // On 29.03.2026 the clocks jump from 02:00 to 03:00.
      LocalTime.ToUtc(new DateTime(2026, 3, 29, 2, 30, 0), Berlin).Should().BeNull();
      LocalTime.ToUtc(new DateTime(2026, 3, 29, 3, 0, 0), Berlin)
         .Should().Be(new DateTime(2026, 3, 29, 1, 0, 0, DateTimeKind.Utc));
   }

   [Fact]
   public void ToUtc_resultIsUtc() {
      LocalTime.ToUtc(new DateTime(2026, 8, 4, 14, 0, 0), Berlin)!.Value.Kind
         .Should().Be(DateTimeKind.Utc);
   }
}
