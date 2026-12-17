
namespace TrattoriaMaui.Pages;

public partial class RoleSelectionPage : ContentPage
{
    public RoleSelectionPage()
    {
        InitializeComponent();
    }

    private async void AdminClicked(
        object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new LoginPage("Admin"));
    }

    private async void WaiterClicked(
        object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new LoginPage("Waiter"));
    }
}
