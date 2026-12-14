using System.Windows;
using System.Net.Http.Json;
using System.Net.Http.Headers;
namespace StaffAccessClient;
public partial class LoginWindow : Window
{
    public LoginWindow() => InitializeComponent();
    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        // TODO: сделайте обработчик async, отправьте логин и пароль,
        // получите JWT, установите Bearer и откройте MainWindow.
        
        ApiClient.Client.DefaultRequestHeaders.Authorization = null;

        var user = new
        {
            Login = LoginBox.Text,
            Password = PasswordBox.Password
        };
        using var response = await ApiClient.Client.PostAsJsonAsync("api/auth/login", user);

        if (!response.IsSuccessStatusCode)
        {
            ResultText.Text = $"Ошибка входа: {(int)response.StatusCode}";
            return;
        }

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
       
            ApiClient.Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", result.Data);

        MainWindow w = new MainWindow();
        w.Show();
        Close();
    }

    private void Guest_Click(object sender, RoutedEventArgs e)
    {
        MainWindow w = new MainWindow();
        w.Show();
        Close();
    }
}
