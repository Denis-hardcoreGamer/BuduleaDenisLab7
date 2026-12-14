using BuduleaDenisLab7.Data;
using BuduleaDenisLab7.Models;

namespace BuduleaDenisLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    List<ShopList> shopLists = [];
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
            await DisplayAlertAsync("Fără conexiune",
            "Verificați conexiunea la internet.", "OK");
            return;
        }
        try
        {
            shopLists = await service.GetShopListsAsync();
            collectionView.ItemsSource = shopLists;
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
            $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }
    void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue?.Trim();
        collectionView.ItemsSource = string.IsNullOrWhiteSpace(searchText)
            ? shopLists
            : shopLists.Where(slist =>
                slist.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase));
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string,
        object>
        {
            ["ShopList"] = new ShopList()
        });
    }
    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;
        collectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string,
        object>
        {
            ["ShopList"] = slist
        });
    }
}