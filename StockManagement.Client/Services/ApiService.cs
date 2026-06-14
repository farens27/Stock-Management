using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using StockManagement.Shared.Models;

namespace StockManagement.Client.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly AuthenticationStateProvider _authStateProvider;
    private readonly NavigationManager _navigationManager;

    public ApiService(HttpClient httpClient, AuthenticationStateProvider authStateProvider, NavigationManager navigationManager)
    {
        _httpClient = httpClient;
        _authStateProvider = authStateProvider;
        _navigationManager = navigationManager;
    }

    private async Task HandleUnauthorizedAsync()
    {
        if (_authStateProvider is AuthService authService)
        {
            await authService.Logout();
        }
        _navigationManager.NavigateTo("login", forceLoad: true);
    }

    private async Task<T> HandleApiCallAsync<T>(Func<Task<T>> apiCall)
    {
        try
        {
            return await apiCall();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await HandleUnauthorizedAsync();
            return default!;
        }
        catch (Exception)
        {
            throw;
        }
    }

    private async Task HandleApiCallAsync(Func<Task> apiCall)
    {
        try
        {
            await apiCall();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await HandleUnauthorizedAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<Category>> GetCategoriesAsync() =>
        await HandleApiCallAsync(async () => await _httpClient.GetFromJsonAsync<List<Category>>("api/categories") ?? new List<Category>());

    public async Task<Category?> GetCategoryAsync(int id) =>
        await HandleApiCallAsync(async () => await _httpClient.GetFromJsonAsync<Category>($"api/categories/{id}"));

    public async Task CreateCategoryAsync(Category category) =>
        await HandleApiCallAsync(async () =>
        {
            var response = await _httpClient.PostAsJsonAsync("api/categories", category);
            response.EnsureSuccessStatusCode();
        });

    public async Task UpdateCategoryAsync(int id, Category category) =>
        await HandleApiCallAsync(async () =>
        {
            var response = await _httpClient.PutAsJsonAsync($"api/categories/{id}", category);
            response.EnsureSuccessStatusCode();
        });

    public async Task DeleteCategoryAsync(int id) =>
        await HandleApiCallAsync(async () =>
        {
            var response = await _httpClient.DeleteAsync($"api/categories/{id}");
            response.EnsureSuccessStatusCode();
        });

    public async Task<List<Product>> GetProductsAsync() =>
        await HandleApiCallAsync(async () => await _httpClient.GetFromJsonAsync<List<Product>>("api/products") ?? new List<Product>());

    public async Task<Product?> GetProductAsync(int id) =>
        await HandleApiCallAsync(async () => await _httpClient.GetFromJsonAsync<Product>($"api/products/{id}"));

    public async Task CreateProductAsync(Product product) =>
        await HandleApiCallAsync(async () =>
        {
            var response = await _httpClient.PostAsJsonAsync("api/products", product);
            response.EnsureSuccessStatusCode();
        });

    public async Task UpdateProductAsync(int id, Product product) =>
        await HandleApiCallAsync(async () =>
        {
            var response = await _httpClient.PutAsJsonAsync($"api/products/{id}", product);
            response.EnsureSuccessStatusCode();
        });

    public async Task DeleteProductAsync(int id) =>
        await HandleApiCallAsync(async () =>
        {
            var response = await _httpClient.DeleteAsync($"api/products/{id}");
            response.EnsureSuccessStatusCode();
        });
}
