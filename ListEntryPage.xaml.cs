using PopMadalinaCristinaLab7.Data;
using PopMadalinaCristinaLab7.Models;

namespace PopMadalinaCristinaLab7;

public partial class ListEntryPage : ContentPage
{
	readonly ShoppingListDatabase database;
	public ListEntryPage(ShoppingListDatabase database)
	{
		InitializeComponent();
		this.database = database;
	}
    // Se execută de fiecare dată când pagina devine vizibilă, 
    // deci și la revenirea din pagina ListPage. 
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        collectionView.ItemsSource = await database.GetShopListsAsync();
    }
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        var text = e.NewTextValue;

        collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
            ? await database.GetShopListsAsync()
            : await database.SearchShopListsAsync(text);
    }
    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string,object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        // deselectăm elementul, ca aceeași listă să poată fi aleasă din nou 
        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string,object>
        {
            ["ShopList"] = slist
        });
    }
}