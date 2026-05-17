using System.Windows;
using Kleinunternehmer.Client.Api;
using Kleinunternehmer.Client.Services;

namespace Kleinunternehmer.Client;

public partial class LoginWindow : Window
{
    private readonly TokenStorage _tokenStorage = new();

    public LoginWindow()
    {
        InitializeComponent();

        var savedBaseUrl = _tokenStorage.LoadBaseUrl();
        var savedToken = _tokenStorage.LoadToken();

        if (!string.IsNullOrWhiteSpace(savedBaseUrl)) BaseUrlTextBox.Text = savedBaseUrl;

        if (!string.IsNullOrWhiteSpace(savedToken)) TokenPasswordBox.Password = savedToken;
    }

    private async void ConnectButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            StatusTextBlock.Text = "Verbinde...";

            var baseUrl = BaseUrlTextBox.Text.Trim();
            var token = TokenPasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                StatusTextBlock.Text = "Bitte API Basis-URL eingeben.";
                return;
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                StatusTextBlock.Text = "Bitte API Token eingeben.";
                return;
            }

            var api = new KleinunternehmerApiClient(baseUrl);
            api.SetBearerToken(token);

            await api.EnsureConnectedAsync();

            if (RememberTokenCheckBox.IsChecked == true) _tokenStorage.Save(baseUrl, token);

            var mainWindow = new MainWindow(api);
            mainWindow.Show();

            Close();
        }
        catch (Exception exception)
        {
            StatusTextBlock.Text = exception.Message;
        }
    }

    private void ClearTokenButton_Click(object sender, RoutedEventArgs e)
    {
        _tokenStorage.Clear();
        TokenPasswordBox.Password = "";
        StatusTextBlock.Text = "Gespeicherte Zugangsdaten gelöscht.";
    }
}