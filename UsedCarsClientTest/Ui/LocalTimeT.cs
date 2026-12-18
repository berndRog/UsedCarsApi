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

   [Theory]
   [InlineData("2026-10-20T12:20:45", "2026-10-20T15:00:00")]
   [InlineData("2026-10-20T12:00:00", "2026-10-20T15:00:00")]
   [InlineData("2026-10-20T21:30:00", "2026-10-21T00:00:00")]
   // 01:30 before summer time starts: 02:00 does not exist.
   [InlineData("2026-03-29T00:30:00", "2026-03-29T03:00:00")]
   public void NextFullHour_isLocalTime(string utcNow, string expected) {
      var now = DateTime.SpecifyKind(DateTime.Parse(utcNow), DateTimeKind.Utc);

      LocalTime.NextFullHour(now, Berlin).Should().Be(DateTime.Parse(expected));
   }

   [Fact]
   public void ToUtc_resultIsUtc() {
      LocalTime.ToUtc(new DateTime(2026, 8, 4, 14, 0, 0), Berlin)!.Value.Kind
         .Should().Be(DateTimeKind.Utc);
   }
}
