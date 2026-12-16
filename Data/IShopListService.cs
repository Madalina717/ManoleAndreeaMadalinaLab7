using ManoleAndreeaMadalinaLab7.Models;

namespace ManoleAndreeaMadalinaLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task SaveShopListAsync(ShopList slist);
    Task DeleteShopListAsync(ShopList slist);
}