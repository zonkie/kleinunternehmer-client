using System.Windows;

namespace Kleinunternehmer.Client.Windows;

public partial class ContactDialog : Window
{
    public ContactDialog()
    {
        InitializeComponent();
    }

    public string ContactName => NameTextBox.Text.Trim();
    public string? ContactEmail => string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim();

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ContactName))
        {
            MessageBox.Show("Bitte Namen eingeben.", "Validierung", MessageBoxButton.OK, MessageBoxImage.Warning);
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