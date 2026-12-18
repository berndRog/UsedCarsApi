using AwesomeAssertions;
using Microsoft.AspNetCore.Components.Forms;
using UsedCarsClient.Ui.Components;

namespace UsedCarsClientTest.Ui;

public sealed class ImageUploadT {
   private static InputFileChangeEventArgs Selection(int count) =>
      new([.. Enumerable.Range(1, count).Select(i => new FakeFile($"{i}.png"))]);

   [Theory]
   [InlineData(9, 5, 5)]
   [InlineData(12, 8, 8)] // more than the default limit of GetMultipleFiles (10)
   [InlineData(5, 5, 5)]
   [InlineData(2, 5, 2)]
   [InlineData(3, 0, 0)]
   public void SelectFiles_keepsTheFirst(int selected, int maxCount, int expected) {
      var files = ImageUpload.SelectFiles(Selection(selected), maxCount);

      files.Select(f => f.Name).Should()
         .Equal(Enumerable.Range(1, expected).Select(i => $"{i}.png"));
   }

   [Theory]
   [InlineData(5, 4, "5 Bilder wurden übernommen. 4 Bilder wurden nicht übernommen, weil höchstens 8 möglich sind.")]
   [InlineData(1, 1, "1 Bild wurde übernommen. 1 Bild wurde nicht übernommen, weil höchstens 8 möglich sind.")]
   public void SkippedText_singularAndPlural(int uploaded, int skipped, string expected) {
      ImageUpload.SkippedText(uploaded, skipped).Should().Be(expected);
   }

   private sealed record FakeFile(string Name) : IBrowserFile {
      public DateTimeOffset LastModified => default;
      public long Size => 1;
      public string ContentType => "image/png";
      public Stream OpenReadStream(long maxAllowedSize, CancellationToken cancellationToken) => Stream.Null;
   }
}
