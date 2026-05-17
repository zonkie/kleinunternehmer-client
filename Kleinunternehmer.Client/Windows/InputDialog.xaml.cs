using System.Windows;
using System.Windows.Controls;

namespace Kleinunternehmer.Client.Windows;

public partial class InputDialog : Window
{
    private readonly Dictionary<string, TextBox> _textBoxes = new();

    public InputDialog(string title, IReadOnlyDictionary<string, string> fields)
    {
        InitializeComponent();

        Title = title;
        TitleTextBlock.Text = title;

        FieldsGrid.RowDefinitions.Clear();

        var stack = new StackPanel();
        FieldsGrid.Children.Add(stack);

        foreach (var field in fields)
        {
            stack.Children.Add(new TextBlock
            {
                Text = field.Key,
                Margin = new Thickness(0, 0, 0, 4)
            });

            var textBox = new TextBox
            {
                Text = field.Value,
                Margin = new Thickness(0, 0, 0, 10)
            };

            stack.Children.Add(textBox);
            _textBoxes[field.Key] = textBox;
        }
    }

    public string GetValue(string key)
    {
        return _textBoxes.TryGetValue(key, out var textBox)
            ? textBox.Text.Trim()
            : "";
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}