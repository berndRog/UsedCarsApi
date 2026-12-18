using Microsoft.AspNetCore.Components;
using UsedCarsClient.Api.Errors;

namespace UsedCarsClient.Ui.Pages.Common;

// Loading state shared by lists and forms.
public abstract class BasePage : ComponentBase {
   protected bool IsLoading { get; set; }
   protected ApiError? LoadError { get; set; }

   protected void StartLoading() {
      IsLoading = true;
      LoadError = null;
   }

   protected void StopLoading() => IsLoading = false;
}
