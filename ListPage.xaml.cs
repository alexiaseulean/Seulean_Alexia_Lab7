using SeuleanAlexiaLab7.Data;
using SeuleanAlexiaLab7.Models;

namespace SeuleanAlexiaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }
        if (slist.Budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid",
                "Bugetul trebuie să fie un număr pozitiv.", "OK");
            return;
        }
        slist.Date = DateTime.Now;

        try
        {
            bool saved = await service.SaveShopListAsync(slist);
            if (!saved)
            {
                // Sarcina 2: serverul a răspuns 409 Conflict
                await DisplayAlertAsync("Descriere duplicată",
                    "Există deja o listă cu această descriere.", "OK");
                return;
            }
            await Shell.Current.GoToAsync("..");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync("Eroare",
                "Lista nu a putut fi salvată. Serviciul web nu răspunde.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;

            try
            {
                await service.DeleteShopListAsync(slist.ID);
            }
            catch (HttpRequestException)
            {
                await DisplayAlertAsync("Eroare",
                    "Lista nu a putut fi ștearsă. Serviciul web nu răspunde.", "OK");
                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
}
