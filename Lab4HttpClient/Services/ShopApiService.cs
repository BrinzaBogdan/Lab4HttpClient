using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using System.Text;
using System.Text.Json;
using Lab4HttpClient.Models;

namespace Lab4HttpClient.Services;

public class ShopApiService
{
    private readonly HttpClient _client;

    public ShopApiService()
    {
        _client = new HttpClient();
        _client.BaseAddress = new Uri("https://localhost:5001/api/category/");
    }

    public async Task<List<CategoryDto>?> GetCategories()
    {
        var res = await _client.GetAsync("categories");
        var json = await res.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<CategoryDto>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<List<CategoryDto>?> GetCategory(long id)
    {
        var res = await _client.GetAsync($"categories/{id}");
        var json = await res.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<CategoryDto>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task CreateCategory(string title)
    {
        var obj = new { title };
        var json = JsonSerializer.Serialize(obj);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        await _client.PostAsync("categories", content);
    }

    public async Task DeleteCategory(long id)
    {
        await _client.DeleteAsync($"categories/{id}");
    }

    public async Task UpdateCategory(long id, string title)
    {
        var obj = new { title };
        var json = JsonSerializer.Serialize(obj);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        await _client.PutAsync($"{id}", content);
    }

    public async Task CreateProduct(long categoryId, string title, decimal price)
    {
        var obj = new
        {
            title,
            price
        };

        var json = JsonSerializer.Serialize(obj);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        await _client.PostAsync($"categories/{categoryId}/products", content);
    }

    public async Task<List<ProductDto>?> GetProducts(long categoryId)
    {
        var res = await _client.GetAsync($"categories/{categoryId}/products");
        var json = await res.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<ProductDto>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
}