using TrattoriaMaui.Services;

namespace TrattoriaMaui;

public partial class MainPage : ContentPage
{
    private readonly ApiService _api = new();

    public MainPage()
    {
        InitializeComponent();
    }

    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMenuAsync();
    }

    private async Task LoadMenuAsync()
    {
        LoadingMenu.IsRunning = true;
        LoadingMenu.IsVisible = true;
        MenuContainer.Clear(); 
        
        var menu = await _api.GetMenuAsync();

        LoadingMenu.IsRunning = false;
        LoadingMenu.IsVisible = false;

        if (menu.Count == 0)
        {
            MenuContainer.Add(new Label { Text = "Не удалось загрузить меню. Проверьте подключение к API.", TextColor = Colors.Red });
            return;
        }

        
        foreach (var cat in menu)
        {
            MenuContainer.Add(new Label
            {
                Text = cat.NameRu,
                FontSize = 22,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.DarkRed,
                Margin = new Thickness(0, 15, 0, 5)
            });

            foreach (var dish in cat.Dishes ?? new())
            {
                var grid = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitionCollection
                    {
                        new ColumnDefinition(GridLength.Star),
                        new ColumnDefinition(GridLength.Auto)
                    }
                };

                grid.Add(new Label
                {
                    Text = $"{dish.NameRu} ({dish.WeightGrams ?? 0} г)",
                    FontSize = 15,
                    VerticalOptions = LayoutOptions.Center
                }, 0, 0);

                grid.Add(new Label
                {
                    Text = $"{dish.Price:F2} ₽",
                    FontSize = 15,
                    TextColor = Colors.DarkGreen,
                    VerticalOptions = LayoutOptions.Center
                }, 1, 0);

                MenuContainer.Add(grid);
            }
        }
    }

    private async void OnRefreshMenu(object sender, EventArgs e)
    {
        await LoadMenuAsync();
        RefreshViewMenu.IsRefreshing = false;
    }

    private async void OnMenuClick(object sender, EventArgs e)
    {
        await LoadMenuAsync();
    }

    
    private async void OnGuestsClick(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GuestsPage(_api));
    }

    private async void OnOrdersClick(object sender, EventArgs e)
    {
        await DisplayAlert("Инфо", "Экран заказов в разработке", "ОК");
    }
}