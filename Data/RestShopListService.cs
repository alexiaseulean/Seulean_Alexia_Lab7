using System.Net;
using System.Net.Http.Json;
using SeuleanAlexiaLab7.Models;

namespace SeuleanAlexiaLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>(Constants.ShopListsUrl) ?? new();
    }

    // Sarcina 1 - căutarea se face pe server
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        string url = $"{Constants.ShopListsUrl}/search?text={Uri.EscapeDataString(text)}";
        return await client.GetFromJsonAsync<List<ShopList>>(url) ?? new();
    }

    public async Task<bool> SaveShopListAsync(ShopList item)
    {
        HttpResponseMessage response = item.ID == 0
            ? await client.PostAsJsonAsync(Constants.ShopListsUrl, item)
            : await client.PutAsJsonAsync($"{Constants.ShopListsUrl}/{item.ID}", item);

        // Sarcina 2 - serverul răspunde 409 dacă descrierea există deja
        if (response.StatusCode == HttpStatusCode.Conflict)
            return false;

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task DeleteShopListAsync(int id)
    {
        var response = await client.DeleteAsync($"{Constants.ShopListsUrl}/{id}");
        response.EnsureSuccessStatusCode();
    }
}