using TrattoriaMaui.Services;
using TrattoriaMaui.Models;
namespace TrattoriaMaui;

public partial class GuestsPage : ContentPage
{
    private readonly ApiService _api;
    private List<Guest> _allGuests = new();

    public GuestsPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadGuestsAsync();
    }

    private async Task LoadGuestsAsync()
    {
        var guestsFromApi = await _api.GetGuestsAsync();


        List<Models.Guest> guests = guestsFromApi.ToList();
        _allGuests = guests;

        GuestsList.ItemsSource = (System.Collections.IEnumerable)_allGuests;
    }

    private async void OnDeleteGuest(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var guestId = (int)button.CommandParameter;

        bool confirm = await DisplayAlert("Удаление", "Удалить гостя и все его заказы?", "Да", "Нет");
        if (!confirm) return;

        bool ok = await _api.DeleteGuestAsync(guestId);
        if (ok)
        {
            await LoadGuestsAsync(); 
        }
        else
        {
            await DisplayAlert("Ошибка", "Не удалось удалить гостя (возможно, есть активные заказы).", "ОК");
        }
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        string searchText = e.NewTextValue;

        if (string.IsNullOrWhiteSpace(searchText))
        {
            GuestsList.ItemsSource = (System.Collections.IEnumerable)_allGuests;
            return;
        }

        var filtered = new List<Guest>();

        foreach (var guest in _allGuests)
        {
            if (guest.LastName != null)
            {
                string lastNameStr = (string)guest.LastName;
                string searchStr = (string)searchText;

                if (lastNameStr.ToLower().Contains(searchStr.ToLower()))
                {
                    filtered.Add(guest);
                }
            }
        }

     
        GuestsList.ItemsSource = null;
        GuestsList.ItemsSource = (System.Collections.IEnumerable)filtered.ToList();
    }
}