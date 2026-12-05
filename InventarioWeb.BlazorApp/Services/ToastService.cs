namespace InventarioWeb.BlazorApp.Services;

public enum ToastType
{
    Success,
    Error,
    Info,
    Warning
}

public record ToastMessage(Guid Id, string Text, ToastType Type);

/// <summary>
/// Notificaciones ligeras sin dependencias externas. El contenedor vive en MainLayout.
/// </summary>
public class ToastService
{
    public event Action<ToastMessage>? OnShow;

    public void Show(string text, ToastType type = ToastType.Info)
    {
        OnShow?.Invoke(new ToastMessage(Guid.NewGuid(), text, type));
    }

    public void Success(string text) => Show(text, ToastType.Success);
    public void Error(string text) => Show(text, ToastType.Error);
    public void Info(string text) => Show(text, ToastType.Info);
    public void Warning(string text) => Show(text, ToastType.Warning);
}
