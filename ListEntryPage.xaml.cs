using SeuleanAlexiaLab7.Data;
using SeuleanAlexiaLab7.Models;

namespace SeuleanAlexiaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // păstrăm filtrul la revenirea din ListPage
        await LoadListsAsync(searchBar.Text);
    }

    // Sarcina 1: căutare la fiecare modificare a textului
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadListsAsync(e.NewTextValue);
    }

    // dacă textul e gol, afișăm toate listele
    async Task LoadListsAsync(string? text)
    {
        collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
            ? await database.GetShopListsAsync()
            : await database.SearchShopListsAsync(text);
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