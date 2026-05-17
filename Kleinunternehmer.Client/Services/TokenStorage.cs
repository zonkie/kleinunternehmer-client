using System.IO;

namespace Kleinunternehmer.Client.Services;

public sealed class TokenStorage
{
    private readonly string _baseUrlPath;
    private readonly string _directory;
    private readonly string _tokenPath;

    public TokenStorage()
    {
        _directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "KleinunternehmerClient"
        );

        _tokenPath = Path.Combine(_directory, "token.txt");
        _baseUrlPath = Path.Combine(_directory, "baseurl.txt");
    }

    public string? LoadToken()
    {
        return File.Exists(_tokenPath) ? File.ReadAllText(_tokenPath).Trim() : null;
    }

    public string? LoadBaseUrl()
    {
        return File.Exists(_baseUrlPath) ? File.ReadAllText(_baseUrlPath).Trim() : null;
    }

    public void Save(string baseUrl, string token)
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(_baseUrlPath, baseUrl.Trim());
        File.WriteAllText(_tokenPath, token.Trim());
    }

    public void Clear()
    {
        if (File.Exists(_tokenPath)) File.Delete(_tokenPath);

        if (File.Exists(_baseUrlPath)) File.Delete(_baseUrlPath);
    }
}