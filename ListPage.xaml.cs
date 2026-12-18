using PopMadalinaCristinaLab7.Data;
using PopMadalinaCristinaLab7.Models;

namespace PopMadalinaCristinaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    // Primește parametrii transmiși prin GoToAsync 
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
        slist.Date = DateTime.Now;
        try
        {
            await service.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (HttpRequestException ex)
        {
            // descrierea trebuie să fie unică (atributul [Unique]) 
            await DisplayAlertAsync("Eroare",$"Lista nu a putut fi salvata: {ex.Message}", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        // o listă nouă, nesalvată (ID = 0), nu există încă în baza de date 
        if (slist.Id != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;

            try
            {
                await service.DeleteShopListAsync(slist);
            }
            catch (HttpRequestException ex)
            {
                await DisplayAlertAsync("Eroare",
                $"Lista nu a putut fi ștearsă: {ex.Message}", "OK");
                return;
            }
        }
        await Shell.Current.GoToAsync("..");
    }
}