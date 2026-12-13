using CampeanAncaLusiaLab7.Data;
using CampeanAncaLusiaLab7.Models;

namespace CampeanAncaLusiaLab7;

public partial class ListEntryPage : ContentPage
{
    private readonly ShoppingListDatabase database;
    private int searchVersion;

    public ListEntryPage(ShoppingListDatabase database)
    {
        this.database = database;
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshListsAsync();
    }

    private async Task RefreshListsAsync()
    {
        int currentVersion = ++searchVersion;

        var lists = await database.SearchShopListsAsync(
            searchBar.Text ?? string.Empty);

        if (currentVersion == searchVersion)
            collectionView.ItemsSource = lists;
    }

    private async void OnSearchTextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        if (collectionView is null)
            return;

        await RefreshListsAsync();
    }

    private async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    private async void OnSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }
}