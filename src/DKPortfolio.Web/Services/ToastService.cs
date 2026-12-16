namespace DKPortfolio.Web.Services;

public enum ToastKind { Success, Error }

public record ToastMessage(Guid Id, string Text, ToastKind Kind);

/// <summary>Circuit-scoped notifications shown by the admin layout.</summary>
public class ToastService
{
    public event Action<ToastMessage>? OnShow;

    public void Success(string text) => OnShow?.Invoke(new(Guid.NewGuid(), text, ToastKind.Success));
    public void Error(string text) => OnShow?.Invoke(new(Guid.NewGuid(), text, ToastKind.Error));
}
