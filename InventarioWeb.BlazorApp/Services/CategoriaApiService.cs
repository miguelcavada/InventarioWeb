using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface ICategoriaApiService
{
    Task<ApiResponse<List<Categoria>>> GetCategoriasAsync();
    Task<ApiResponse<Categoria>> GetCategoriaByIdAsync(int id);
    Task<ApiResponse<List<Producto>>> GetProductosPorCategoriaAsync(int categoriaId);
    Task<ApiResponse<Categoria>> CreateCategoriaAsync(Categoria categoria);
    Task<ApiResponse<Categoria>> UpdateCategoriaAsync(int id, Categoria categoria);
    Task<ApiResponse<object>> DeleteCategoriaAsync(int id);
}

public class CategoriaApiService : ICategoriaApiService
{
    private readonly ApiClient _api;

    public CategoriaApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<List<Categoria>>> GetCategoriasAsync() =>
        _api.GetAsync<List<Categoria>>("api/categorias");

    public Task<ApiResponse<Categoria>> GetCategoriaByIdAsync(int id) =>
        _api.GetAsync<Categoria>($"api/categorias/{id}");

    public Task<ApiResponse<List<Producto>>> GetProductosPorCategoriaAsync(int categoriaId) =>
        _api.GetAsync<List<Producto>>($"api/categorias/{categoriaId}/productos");

    public Task<ApiResponse<Categoria>> CreateCategoriaAsync(Categoria categoria) =>
        _api.PostAsync<Categoria>("api/categorias", categoria);

    public Task<ApiResponse<Categoria>> UpdateCategoriaAsync(int id, Categoria categoria) =>
        _api.PutAsync<Categoria>($"api/categorias/{id}", categoria);

    public Task<ApiResponse<object>> DeleteCategoriaAsync(int id) =>
        _api.DeleteAsync($"api/categorias/{id}");
}
