

namespace Forum.Ui.Services
{
    public record UiError(string Title, string Detail);
    public interface IUiStatus
    {bool IsBusy { get; }

     UiError? Error { get; }
     
     event Action? Changed;
     void Busy(bool on);
     void SetError(UiError? error);
     void ClearError();
    }
}
