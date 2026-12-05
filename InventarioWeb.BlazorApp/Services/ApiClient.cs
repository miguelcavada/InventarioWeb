using System.Net.Http.Json;
using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

/// <summary>
/// Cliente HTTP que normaliza las respuestas de la API ({ success, data, message, error })
/// y evita que un código de error HTTP rompa la interfaz.
/// </summary>
public class ApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResponse<T>> GetAsync<T>(string url)
    {
        try
        {
            using var response = await _httpClient.GetAsync(url);
            return await ReadAsync<T>(response);
        }
        catch (Exception ex)
        {
            return Failure<T>($"No se pudo conectar con la API: {ex.Message}");
        }
    }

    public async Task<ApiResponse<T>> PostAsync<T>(string url, object body)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(url, body);
            return await ReadAsync<T>(response);
        }
        catch (Exception ex)
        {
            return Failure<T>($"No se pudo conectar con la API: {ex.Message}");
        }
    }

    public async Task<ApiResponse<T>> PutAsync<T>(string url, object body)
    {
        try
        {
            using var response = await _httpClient.PutAsJsonAsync(url, body);
            return await ReadAsync<T>(response);
        }
        catch (Exception ex)
        {
            return Failure<T>($"No se pudo conectar con la API: {ex.Message}");
        }
    }

    public async Task<ApiResponse<T>> PatchAsync<T>(string url, object body)
    {
        try
        {
            using var response = await _httpClient.PatchAsJsonAsync(url, body);
            return await ReadAsync<T>(response);
        }
        catch (Exception ex)
        {
            return Failure<T>($"No se pudo conectar con la API: {ex.Message}");
        }
    }

    public async Task<ApiResponse<object>> DeleteAsync(string url)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync(url);
            return await ReadAsync<object>(response);
        }
        catch (Exception ex)
        {
            return Failure<object>($"No se pudo conectar con la API: {ex.Message}");
        }
    }

    private static async Task<ApiResponse<T>> ReadAsync<T>(HttpResponseMessage response)
    {
        ApiResponse<T>? result = null;

        try
        {
            result = await response.Content.ReadFromJsonAsync<ApiResponse<T>>();
        }
        catch
        {
            // Respuesta sin cuerpo JSON (204, error de red, etc.).
        }

        result ??= new ApiResponse<T>();

        if (!response.IsSuccessStatusCode)
        {
            result.Success = false;
            result.Error ??= $"Error {(int)response.StatusCode} ({response.ReasonPhrase})";
        }

        result.Error ??= result.Success ? null : result.Message;
        return result;
    }

    private static ApiResponse<T> Failure<T>(string message) => new()
    {
        Success = false,
        Error = message
    };
}
