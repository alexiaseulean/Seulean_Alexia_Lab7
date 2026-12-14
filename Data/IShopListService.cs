using SeuleanAlexiaLab7.Models;

namespace SeuleanAlexiaLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task<List<ShopList>> SearchShopListsAsync(string text);   // Sarcina 1
    Task<bool> SaveShopListAsync(ShopList item);              // false = descriere duplicată (Sarcina 2)
    Task DeleteShopListAsync(int id);
}