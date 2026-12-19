using PopMadalinaCristinaLab7.Data;
using PopMadalinaCristinaLab7.Models;

namespace PopMadalinaCristinaLab7;

public partial class ListEntryPage : ContentPage
{
	readonly IShopListService service;
    public ListEntryPage(IShopListService service)
	{
		InitializeComponent();
		this.service = service;
	}
    // Se execută de fiecare dată când pagina devine vizibilă, 
    // deci și la revenirea din pagina ListPage. 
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
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
            $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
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
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        try
        {
            collectionView.ItemsSource = string.IsNullOrWhiteSpace(e.NewTextValue)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(e.NewTextValue);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Căutarea a eșuat: {ex.Message}", "OK");
        }
    }
    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }
}