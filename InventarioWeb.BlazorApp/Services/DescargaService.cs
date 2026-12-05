using InventarioWeb.BlazorApp.Models;
using Microsoft.JSInterop;

namespace InventarioWeb.BlazorApp.Services;

/// <summary>
/// Guarda en el equipo un archivo recibido de la API y avisa del resultado.
/// </summary>
public class DescargaService
{
    private readonly IJSRuntime _js;
    private readonly ToastService _toast;

    public DescargaService(IJSRuntime js, ToastService toast)
    {
        _js = js;
        _toast = toast;
    }

    public async Task DescargarAsync(ApiResponse<ArchivoDescarga> resultado)
    {
        if (!resultado.Success || resultado.Data is null)
        {
            _toast.Error(resultado.Error ?? "No se pudo generar el reporte.");
            return;
        }

        await _js.InvokeVoidAsync(
            "downloadFileFromBase64",
            resultado.Data.Nombre,
            resultado.Data.ContentType,
            Convert.ToBase64String(resultado.Data.Contenido));

        _toast.Success($"Reporte descargado: {resultado.Data.Nombre}");
    }
}
