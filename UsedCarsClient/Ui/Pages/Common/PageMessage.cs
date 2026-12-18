namespace UsedCarsClient.Ui.Pages.Common;

// Carries one success message from a form to the list.
// Take() clears it, so the list shows it only once.
public sealed class PageMessage {
   private string? _text;

   public void Set(string text) => _text = text;

   public string? Take() {
      var text = _text;
      _text = null;
      return text;
   }
}
