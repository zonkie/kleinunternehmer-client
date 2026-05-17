using System.Windows;

namespace Kleinunternehmer.Client.Windows;

public partial class ProductDialog : Window
{
    public ProductDialog()
    {
        InitializeComponent();
    }

    public string Sku => SkuTextBox.Text.Trim();
    public string ProductName => NameTextBox.Text.Trim();
    public string NetPrice => NetPriceTextBox.Text.Trim();

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Sku))
        {
            MessageBox.Show("Bitte SKU eingeben.", "Validierung", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(ProductName))
        {
            MessageBox.Show("Bitte Produktnamen eingeben.", "Validierung", MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}