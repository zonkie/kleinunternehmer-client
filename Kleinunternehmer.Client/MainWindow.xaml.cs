using System.Globalization;
using System.Windows;
using Kleinunternehmer.Client.Api;
using Kleinunternehmer.Client.Models;
using Kleinunternehmer.Client.Windows;

namespace Kleinunternehmer.Client;

public partial class MainWindow : Window
{
    private readonly KleinunternehmerApiClient _api;
    private CompanySettingsDto? _currentSettings;

    public MainWindow(KleinunternehmerApiClient api)
    {
        InitializeComponent();

        _api = api;

        Loaded += async (_, _) => await RefreshAllAsync();
    }

    private async Task RunWithLoadingAsync(string message, Func<Task> action)
    {
        try
        {
            SetLoading(true, message);
            await action();
            StatusTextBlock.Text = "Bereit";
        }
        catch (Exception exception)
        {
            StatusTextBlock.Text = "Fehler";
            MessageBox.Show(exception.Message, "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            SetLoading(false, "");
        }
    }

    private void SetLoading(bool isLoading, string message)
    {
        LoadingTextBlock.Text = message;
        LoadingOverlay.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
        IsEnabled = !isLoading;
        LoadingOverlay.IsEnabled = true;
    }

    private async Task RefreshAllAsync()
    {
        await RunWithLoadingAsync("Lade alle Daten...", async () =>
        {
            await RefreshDashboardCoreAsync();
            await RefreshContactsCoreAsync();
            await RefreshProductsCoreAsync();
            await RefreshInvoicesCoreAsync();
            await RefreshOrdersCoreAsync();
            await RefreshPaymentsCoreAsync();
            await RefreshStocksCoreAsync();
            await RefreshAdminCoreAsync();
            await RefreshSettingsCoreAsync();
        });
    }

    private async Task RefreshDashboardCoreAsync()
    {
        var metrics = await _api.GetDashboardMetricsAsync();

        if (metrics is null) return;

        DashboardRevenueTextBlock.Text = FormatEuro(metrics.RevenueCurrentYear);
        DashboardDraftTextBlock.Text = metrics.DraftInvoices.ToString(CultureInfo.InvariantCulture);
        DashboardFinalTextBlock.Text = metrics.FinalInvoices.ToString(CultureInfo.InvariantCulture);
        DashboardPaidTextBlock.Text = metrics.PaidInvoices.ToString(CultureInfo.InvariantCulture);

        DashboardThresholdProgressBar.Value = Math.Min(100, metrics.SmallBusinessThresholdPercent);
        DashboardThresholdTextBlock.Text =
            $"{metrics.SmallBusinessThresholdPercent:0.##}% von {FormatEuro(metrics.SmallBusinessThreshold)} erreicht.";

        DashboardWarningTextBlock.Text = metrics.SmallBusinessThresholdWarning
            ? "Hinweis: Die §19-UStG-Grenze sollte geprÜft werden."
            : "";
    }

    private async Task RefreshContactsCoreAsync()
    {
        ContactsGrid.ItemsSource = await _api.GetContactsAsync();
    }

    private async Task RefreshProductsCoreAsync()
    {
        ProductsGrid.ItemsSource = await _api.GetProductsAsync();
    }

    private async Task RefreshInvoicesCoreAsync()
    {
        InvoicesGrid.ItemsSource = await _api.GetInvoicesAsync();
    }

    private async Task RefreshOrdersCoreAsync()
    {
        OrdersGrid.ItemsSource = await _api.GetOrdersAsync();
    }

    private async Task RefreshPaymentsCoreAsync()
    {
        PaymentsGrid.ItemsSource = await _api.GetPaymentsAsync();
    }

    private async Task RefreshStocksCoreAsync()
    {
        StocksGrid.ItemsSource = await _api.GetStockMovementsAsync();
    }

    private async Task RefreshAdminCoreAsync()
    {
        UsersGrid.ItemsSource = await _api.GetUsersAsync();
        RolesGrid.ItemsSource = await _api.GetRolesAsync();
        PermissionsGrid.ItemsSource = await _api.GetPermissionsAsync();
    }

    private async Task RefreshSettingsCoreAsync()
    {
        _currentSettings = await _api.GetCompanySettingsAsync();

        if (_currentSettings is null) return;

        CompanyNameTextBox.Text = _currentSettings.CompanyName ?? "";
        CompanyOwnerTextBox.Text = _currentSettings.CompanyOwner ?? "";
        CompanyStreetTextBox.Text = _currentSettings.CompanyStreet ?? "";
        CompanyPostalCodeTextBox.Text = _currentSettings.CompanyPostalCode ?? "";
        CompanyCityTextBox.Text = _currentSettings.CompanyCity ?? "";
        CompanyCountryTextBox.Text = _currentSettings.CompanyCountry ?? "";
        CompanyEmailTextBox.Text = _currentSettings.CompanyEmail ?? "";
        CompanyPhoneTextBox.Text = _currentSettings.CompanyPhone ?? "";
        CompanyWebsiteTextBox.Text = _currentSettings.CompanyWebsite ?? "";
        CompanyTaxNumberTextBox.Text = _currentSettings.CompanyTaxNumber ?? "";
        CompanyIbanTextBox.Text = _currentSettings.CompanyIban ?? "";
        CompanyBicTextBox.Text = _currentSettings.CompanyBic ?? "";
        CompanyBankNameTextBox.Text = _currentSettings.CompanyBankName ?? "";
        InvoiceSmallBusinessNoticeTextBox.Text = _currentSettings.InvoiceSmallBusinessNotice ?? "";
    }

    private CompanySettingsDto BuildSettingsFromForm()
    {
        return new CompanySettingsDto
        {
            CompanyName = CompanyNameTextBox.Text.Trim(),
            CompanyOwner = CompanyOwnerTextBox.Text.Trim(),
            CompanyStreet = CompanyStreetTextBox.Text.Trim(),
            CompanyPostalCode = CompanyPostalCodeTextBox.Text.Trim(),
            CompanyCity = CompanyCityTextBox.Text.Trim(),
            CompanyCountry = CompanyCountryTextBox.Text.Trim(),
            CompanyEmail = CompanyEmailTextBox.Text.Trim(),
            CompanyPhone = CompanyPhoneTextBox.Text.Trim(),
            CompanyWebsite = CompanyWebsiteTextBox.Text.Trim(),
            CompanyTaxNumber = CompanyTaxNumberTextBox.Text.Trim(),
            CompanyIban = CompanyIbanTextBox.Text.Trim(),
            CompanyBic = CompanyBicTextBox.Text.Trim(),
            CompanyBankName = CompanyBankNameTextBox.Text.Trim(),
            InvoiceSmallBusinessNotice = InvoiceSmallBusinessNoticeTextBox.Text.Trim(),
            InvoiceLogoPath = _currentSettings?.InvoiceLogoPath
        };
    }

    private static string FormatEuro(string value)
    {
        if (!decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var number))
            return value + " €";

        return number.ToString("N2", CultureInfo.GetCultureInfo("de-DE")) + " €";
    }

    private async void RefreshAllButton_Click(object sender, RoutedEventArgs e)
    {
        await RefreshAllAsync();
    }

    private async void RefreshDashboardButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Dashboard...", RefreshDashboardCoreAsync);
    }

    private async void RefreshContactsButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Kontakte...", RefreshContactsCoreAsync);
    }

    private async void RefreshProductsButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Produkte...", RefreshProductsCoreAsync);
    }

    private async void RefreshInvoicesButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Rechnungen...", RefreshInvoicesCoreAsync);
    }

    private async void RefreshOrdersButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Aufträge...", RefreshOrdersCoreAsync);
    }

    private async void RefreshPaymentsButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Zahlungen...", RefreshPaymentsCoreAsync);
    }

    private async void RefreshStocksButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Lager...", RefreshStocksCoreAsync);
    }

    private async void RefreshAdminButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Administration...", RefreshAdminCoreAsync);
    }

    private async void RefreshSettingsButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Lade Einstellungen...", RefreshSettingsCoreAsync);
    }

    private async void SaveSettingsButton_Click(object sender, RoutedEventArgs e)
    {
        await RunWithLoadingAsync("Speichere Einstellungen...", async () =>
        {
            _currentSettings = await _api.UpdateCompanySettingsAsync(BuildSettingsFromForm());
            await RefreshSettingsCoreAsync();
        });
    }

    private async void CreateContactButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Kontakt erstellen", new Dictionary<string, string>
        {
            ["Name"] = "",
            ["E-Mail"] = ""
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle Kontakt...", async () =>
        {
            await _api.CreateContactAsync(dialog.GetValue("Name"), dialog.GetValue("E-Mail"));
            await RefreshContactsCoreAsync();
        });
    }

    private async void DeleteContactButton_Click(object sender, RoutedEventArgs e)
    {
        if (ContactsGrid.SelectedItem is not ContactDto contact) return;

        if (MessageBox.Show($"Kontakt {contact.Name} lÖschen?", "Bestätigung", MessageBoxButton.YesNo) !=
            MessageBoxResult.Yes) return;

        await RunWithLoadingAsync("Lösche Kontakt...", async () =>
        {
            await _api.DeleteContactAsync(contact.Id);
            await RefreshContactsCoreAsync();
        });
    }

    private async void CreateProductButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Produkt erstellen", new Dictionary<string, string>
        {
            ["SKU"] = "",
            ["Name"] = "",
            ["Nettopreis"] = "0.00"
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle Produkt...", async () =>
        {
            await _api.CreateProductAsync(dialog.GetValue("SKU"), dialog.GetValue("Name"),
                dialog.GetValue("Nettopreis"));
            await RefreshProductsCoreAsync();
        });
    }

    private async void DeleteProductButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not ProductDto product) return;

        if (MessageBox.Show($"Produkt {product.Name} löschen?", "BestÄtigung", MessageBoxButton.YesNo) !=
            MessageBoxResult.Yes) return;

        await RunWithLoadingAsync("Lösche Produkt...", async () =>
        {
            await _api.DeleteProductAsync(product.Id);
            await RefreshProductsCoreAsync();
        });
    }

    private async void CreateInvoiceButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Rechnung erstellen", new Dictionary<string, string>
        {
            ["Kunden-ID"] = "",
            ["Beschreibung"] = "Dienstleistung",
            ["Menge"] = "1",
            ["Einzelpreis"] = "0.00"
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle Rechnung...", async () =>
        {
            await _api.CreateInvoiceAsync(
                int.Parse(dialog.GetValue("Kunden-ID")),
                dialog.GetValue("Beschreibung"),
                dialog.GetValue("Menge"),
                dialog.GetValue("Einzelpreis")
            );

            await RefreshInvoicesCoreAsync();
            await RefreshDashboardCoreAsync();
        });
    }

    private async void FinalizeInvoiceButton_Click(object sender, RoutedEventArgs e)
    {
        if (InvoicesGrid.SelectedItem is not InvoiceDto invoice) return;

        await RunWithLoadingAsync("Finalisiere Rechnung...", async () =>
        {
            await _api.FinalizeInvoiceAsync(invoice.Id);
            await RefreshInvoicesCoreAsync();
            await RefreshDashboardCoreAsync();
        });
    }

    private async void CreateCorrectionButton_Click(object sender, RoutedEventArgs e)
    {
        if (InvoicesGrid.SelectedItem is not InvoiceDto invoice) return;

        var dialog = new InputDialog("Korrektur / Storno", new Dictionary<string, string>
        {
            ["Typ correction|cancellation"] = "correction",
            ["Betrag"] = invoice.GrossTotal,
            ["Grund"] = ""
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle Korrektur/Storno...", async () =>
        {
            await _api.CreateCorrectionAsync(
                invoice.Id,
                dialog.GetValue("Typ correction|cancellation"),
                dialog.GetValue("Betrag"),
                dialog.GetValue("Grund")
            );

            await RefreshInvoicesCoreAsync();
            await RefreshDashboardCoreAsync();
        });
    }

    private void OpenInvoicePdfButton_Click(object sender, RoutedEventArgs e)
    {
        if (InvoicesGrid.SelectedItem is not InvoiceDto invoice) return;

        _api.OpenWebPath($"api/invoices/{invoice.Id}/pdf");
    }

    private async void CreateOrderButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Auftrag erstellen", new Dictionary<string, string>
        {
            ["Kunden-ID"] = "",
            ["Beschreibung"] = "Dienstleistung",
            ["Menge"] = "1",
            ["Einzelpreis"] = "0.00"
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle Auftrag...", async () =>
        {
            await _api.CreateOrderAsync(
                int.Parse(dialog.GetValue("Kunden-ID")),
                dialog.GetValue("Beschreibung"),
                dialog.GetValue("Menge"),
                dialog.GetValue("Einzelpreis")
            );

            await RefreshOrdersCoreAsync();
        });
    }

    private async void ConvertOrderButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderDto order) return;

        await RunWithLoadingAsync("Wandle Auftrag in Rechnung um...", async () =>
        {
            await _api.ConvertOrderToInvoiceAsync(order.Id);
            await RefreshOrdersCoreAsync();
            await RefreshInvoicesCoreAsync();
        });
    }

    private async void CreatePaymentButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Zahlung erfassen", new Dictionary<string, string>
        {
            ["Rechnungs-ID"] = "",
            ["Betrag"] = "0.00",
            ["Methode"] = "bank_transfer",
            ["Referenz"] = ""
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erfasse Zahlung...", async () =>
        {
            var invoiceIdText = dialog.GetValue("Rechnungs-ID");
            int? invoiceId = string.IsNullOrWhiteSpace(invoiceIdText) ? null : int.Parse(invoiceIdText);

            await _api.CreatePaymentAsync(
                invoiceId,
                dialog.GetValue("Betrag"),
                dialog.GetValue("Methode"),
                dialog.GetValue("Referenz")
            );

            await RefreshPaymentsCoreAsync();
            await RefreshInvoicesCoreAsync();
            await RefreshDashboardCoreAsync();
        });
    }

    private void OpenStocksWebButton_Click(object sender, RoutedEventArgs e)
    {
        _api.OpenWebPath("stocks");
    }

    private async void CreateRoleButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Rolle erstellen", new Dictionary<string, string>
        {
            ["Name"] = "",
            ["Code"] = "ROLE_"
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle Rolle...", async () =>
        {
            await _api.CreateRoleAsync(dialog.GetValue("Name"), dialog.GetValue("Code"));
            await RefreshAdminCoreAsync();
        });
    }

    private async void CreatePermissionButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Berechtigung erstellen", new Dictionary<string, string>
        {
            ["Name"] = "",
            ["Code"] = ""
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle Berechtigung...", async () =>
        {
            await _api.CreatePermissionAsync(dialog.GetValue("Name"), dialog.GetValue("Code"));
            await RefreshAdminCoreAsync();
        });
    }


    private async void CreateUserButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Benutzer erstellen", new Dictionary<string, string>
        {
            ["E-Mail"] = "",
            ["Passwort"] = "",
            ["Anzeigename"] = "",
            ["Aktiv true|false"] = "true"
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle Benutzer...", async () =>
        {
            await _api.CreateUserAsync(
                dialog.GetValue("E-Mail"),
                dialog.GetValue("Passwort"),
                dialog.GetValue("Anzeigename"),
                dialog.GetValue("Aktiv true|false").Equals("true", StringComparison.OrdinalIgnoreCase)
            );

            await RefreshAdminCoreAsync();
        });
    }

    private async void AssignRoleToUserButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Rolle zu Benutzer zuweisen", new Dictionary<string, string>
        {
            ["Benutzer-ID"] = "",
            ["Rollen-ID"] = ""
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Weise Rolle zu...", async () =>
        {
            await _api.AssignRoleToUserAsync(
                int.Parse(dialog.GetValue("Benutzer-ID")),
                int.Parse(dialog.GetValue("Rollen-ID"))
            );

            await RefreshAdminCoreAsync();
        });
    }

    private async void RevokeRoleFromUserButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Rolle von Benutzer entziehen", new Dictionary<string, string>
        {
            ["Benutzer-ID"] = "",
            ["Rollen-ID"] = ""
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Entziehe Rolle...", async () =>
        {
            await _api.RevokeRoleFromUserAsync(
                int.Parse(dialog.GetValue("Benutzer-ID")),
                int.Parse(dialog.GetValue("Rollen-ID"))
            );

            await RefreshAdminCoreAsync();
        });
    }

    private async void AssignPermissionToRoleButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("Berechtigung zu Rolle zuweisen", new Dictionary<string, string>
        {
            ["Rollen-ID"] = "",
            ["Berechtigungs-ID"] = ""
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Weise Berechtigung zu Rolle zu...", async () =>
        {
            await _api.AssignPermissionToRoleAsync(
                int.Parse(dialog.GetValue("Rollen-ID")),
                int.Parse(dialog.GetValue("Berechtigungs-ID"))
            );

            await RefreshAdminCoreAsync();
        });
    }

    private async void ShowEffectivePermissionsButton_Click(object sender, RoutedEventArgs e)
    {
        if (UsersGrid.SelectedItem is not UserDto user)
        {
            MessageBox.Show("Bitte zuerst einen Benutzer auswÄhlen.");
            return;
        }

        await RunWithLoadingAsync("Lade effektive Berechtigungen...", async () =>
        {
            var response = await _api.GetEffectivePermissionsAsync(user.Id);

            if (response is null)
            {
                MessageBox.Show("Keine Daten erhalten.");
                return;
            }

            MessageBox.Show(
                string.Join(Environment.NewLine, response.EffectivePermissions),
                $"Effektive Berechtigungen fÜr {response.Email}"
            );
        });
    }

    private void OpenAdminWebButton_Click(object sender, RoutedEventArgs e)
    {
        _api.OpenWebPath("admin/access");
    }

    private void OpenSettingsWebButton_Click(object sender, RoutedEventArgs e)
    {
        _api.OpenWebPath("settings/company");
    }

    private void OpenArchiveWebButton_Click(object sender, RoutedEventArgs e)
    {
        _api.OpenWebPath("archive");
    }

    private void OpenBackupWebButton_Click(object sender, RoutedEventArgs e)
    {
        _api.OpenWebPath("maintenance/backups");
    }

    private async void CreateGobdExportButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("GoBD Export", new Dictionary<string, string>
        {
            ["Von"] = $"{DateTime.Now:yyyy}-01-01",
            ["Bis"] = $"{DateTime.Now:yyyy-MM-dd}"
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle GoBD Export...", async () =>
        {
            var path = await _api.CreateGobdExportAsync(dialog.GetValue("Von"), dialog.GetValue("Bis"));
            MessageBox.Show($"Export gespeichert:{Environment.NewLine}{path}", "GoBD Export");
        });
    }

    private async void CreateApiTokenButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("API Token erstellen", new Dictionary<string, string>
        {
            ["Name"] = "WPF Client"
        }) { Owner = this };

        if (dialog.ShowDialog() != true) return;

        await RunWithLoadingAsync("Erstelle API Token...", async () =>
        {
            var token = await _api.CreateApiTokenAsync(dialog.GetValue("Name"));
            MessageBox.Show($"Token jetzt kopieren:{Environment.NewLine}{token}", "API Token");
        });
    }
}