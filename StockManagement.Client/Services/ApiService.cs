using System.Net.Http.Json;
using StockManagement.Shared.Models;

namespace StockManagement.Client.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Category>> GetCategoriesAsync() =>
        await _httpClient.GetFromJsonAsync<List<Category>>("api/categories") ?? new List<Category>();

    public async Task<Category?> GetCategoryAsync(int id) =>
        await _httpClient.GetFromJsonAsync<Category>($"api/categories/{id}");

    public async Task CreateCategoryAsync(Category category) =>
        await _httpClient.PostAsJsonAsync("api/categories", category);

    public async Task UpdateCategoryAsync(int id, Category category) =>
        await _httpClient.PutAsJsonAsync($"api/categories/{id}", category);

    public async Task DeleteCategoryAsync(int id) =>
        await _httpClient.DeleteAsync($"api/categories/{id}");

    public async Task<List<Product>> GetProductsAsync() =>
        await _httpClient.GetFromJsonAsync<List<Product>>("api/products") ?? new List<Product>();

    public async Task<Product?> GetProductAsync(int id) =>
        await _httpClient.GetFromJsonAsync<Product>($"api/products/{id}");

    public async Task CreateProductAsync(Product product) =>
        await _httpClient.PostAsJsonAsync("api/products", product);

    public async Task UpdateProductAsync(int id, Product product) =>
        await _httpClient.PutAsJsonAsync($"api/products/{id}", product);

    public async Task DeleteProductAsync(int id) =>
        await _httpClient.DeleteAsync($"api/products/{id}");
}
