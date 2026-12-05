using InventarioWeb.BlazorApp.Models;

namespace InventarioWeb.BlazorApp.Services;

public interface IDashboardApiService
{
    Task<ApiResponse<DashboardData>> GetDashboardAsync();
}

public class DashboardApiService : IDashboardApiService
{
    private readonly ApiClient _api;

    public DashboardApiService(ApiClient api)
    {
        _api = api;
    }

    public Task<ApiResponse<DashboardData>> GetDashboardAsync() =>
        _api.GetAsync<DashboardData>("api/dashboard");
}
