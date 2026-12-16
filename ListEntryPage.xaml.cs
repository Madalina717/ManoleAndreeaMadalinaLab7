using ManoleAndreeaMadalinaLab7.Models;
using ManoleAndreeaMadalinaLab7.Data;


namespace ManoleAndreeaMadalinaLab7;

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
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune","Verificați conexiunea la internet.", "OK");
            return;
        }
        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare", $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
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

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue ?? string.Empty;

        try
        {
            collectionView.ItemsSource = string.IsNullOrWhiteSpace(query)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(query);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Căutarea a eșuat: {ex.Message}", "OK");
        }
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await DisplayAlertAsync("Fără conexiune",
                    "Verificați conexiunea la internet.", "OK");
                return;
            }

            var filter = searchBar.Text ?? string.Empty;
            collectionView.ItemsSource = string.IsNullOrWhiteSpace(filter)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(filter);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi reîmprospătate: {ex.Message}", "OK");
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }
}