using Kleinunternehmer.Client.Infrastructure;

namespace Kleinunternehmer.Client.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private bool _isLoading;
    private string _statusText = "Bereit";

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }
}