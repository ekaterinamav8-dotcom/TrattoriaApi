

using TrattoriaMaui.Models;
using TrattoriaMaui.Services;

namespace TrattoriaMaui.Pages;

public partial class LoginPage : ContentPage
{
    private readonly string _role;
    private readonly ApiService _apiService;

    public LoginPage(string role)
    {
        InitializeComponent();

        _role = role;
        _apiService = new ApiService();

        RoleLabel.Text = role == "Admin"
            ? "Вход администратора"
            : "Вход официанта";
    }

    [Obsolete]
    private async void LoginClicked(object sender, EventArgs e)
    {
        string login = LoginEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Ошибка", "Заполните логин и пароль.", "OK");
            return;
        }

        var request = new LoginEmployeeRequest
        {
            Login = login,
            Password = password
        };

        try
        {
            var response = _role == "Admin"
                ? await _apiService.LoginAdminAsync(request)
                : await _apiService.LoginWaiterAsync(request);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Успешно", "Вход выполнен!", "OK");
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();

                await DisplayAlert("Ошибка входа", string.IsNullOrWhiteSpace(error) ? "Неверный логин или пароль." : error, "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ошибка соединения",
                ex.Message,
                "OK");
        }
    }

    [Obsolete]
    private async void RegisterClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Регистрация",
            "Переходим к регистрации.",
            "OK");
    }
}
