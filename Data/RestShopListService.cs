using ManoleAndreeaMadalinaLab7.Models;
using System.Net;
using System.Net.Http.Json;

namespace ManoleAndreeaMadalinaLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists")
               ?? [];
    }

    public async Task SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            string message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(message)
                    ? "Există deja o listă cu această descriere."
                    : message.Trim('"'));
        }

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = await client.DeleteAsync($"api/shoplists/{slist.ID}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var encodedText = Uri.EscapeDataString(text);
        return await client.GetFromJsonAsync<List<ShopList>>($"api/shoplists/search?text={encodedText}")
               ?? [];
    }
}