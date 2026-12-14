using SeuleanAlexiaLab7.Data;
using SeuleanAlexiaLab7.Models;

namespace SeuleanAlexiaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListsAsync(searchBar.Text);
    }

    // Sarcina 1: căutare pe server la fiecare modificare a textului
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadListsAsync(e.NewTextValue);
    }

    // Sarcina 3: reîncărcare la pull-to-refresh
    async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadListsAsync(searchBar.Text);
        refreshView.IsRefreshing = false;
    }

    async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadListsAsync(searchBar.Text);
    }

    async Task LoadListsAsync(string? text)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync("Eroare",
                "Serviciul web nu răspunde. Verificați că ShoppingListAPI rulează.", "OK");
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}