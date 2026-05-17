using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Kleinunternehmer.Client.Models;

namespace Kleinunternehmer.Client.Api;

public sealed class KleinunternehmerApiClient
{
    private readonly HttpClient _httpClient;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public KleinunternehmerApiClient(string baseUrl)
    {
        BaseUrl = baseUrl.TrimEnd('/');

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl + "/")
        };
    }

    public string BaseUrl { get; }

    public void SetBearerToken(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task EnsureConnectedAsync()
    {
        using var response = await _httpClient.GetAsync("api/me");
        await EnsureSuccessAsync(response);
    }

    public void OpenWebPath(string path)
    {
        var url = BaseUrl + "/" + path.TrimStart('/');

        Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    }

    public async Task<DashboardMetricsDto?> GetDashboardMetricsAsync()
    {
        return await GetAsync<DashboardMetricsDto>("api/dashboard/metrics");
    }

    public async Task<IReadOnlyList<ContactDto>> GetContactsAsync()
    {
        return await GetAsync<List<ContactDto>>("api/contacts") ?? [];
    }

    public async Task<ContactDto?> CreateContactAsync(string name, string? email)
    {
        return await PostAsync<ContactDto>("api/contacts", new { name, email });
    }

    public async Task DeleteContactAsync(int id)
    {
        await DeleteAsync($"api/contacts/{id}");
    }

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync()
    {
        return await GetAsync<List<ProductDto>>("api/products") ?? [];
    }

    public async Task<ProductDto?> CreateProductAsync(string sku, string name, string netPrice)
    {
        return await PostAsync<ProductDto>("api/products", new { sku, name, netPrice });
    }

    public async Task DeleteProductAsync(int id)
    {
        await DeleteAsync($"api/products/{id}");
    }

    public async Task<IReadOnlyList<InvoiceDto>> GetInvoicesAsync()
    {
        return await GetAsync<List<InvoiceDto>>("api/invoices") ?? [];
    }

    public async Task<InvoiceDto?> CreateInvoiceAsync(int customerId, string description, string quantity,
        string unitPrice)
    {
        return await PostAsync<InvoiceDto>("api/invoices", new
        {
            customerId,
            smallBusinessRegulation = true,
            items = new[]
            {
                new
                {
                    description,
                    quantity,
                    unitPrice
                }
            }
        });
    }

    public async Task<InvoiceDto?> FinalizeInvoiceAsync(int invoiceId)
    {
        return await PostAsync<InvoiceDto>($"api/invoices/{invoiceId}/finalize", new { });
    }

    public async Task CreateCorrectionAsync(int invoiceId, string type, string amount, string reason)
    {
        await PostAsync<object>("api/invoice-corrections", new
        {
            invoiceId,
            type,
            amount,
            reason
        });
    }

    public async Task<IReadOnlyList<OrderDto>> GetOrdersAsync()
    {
        return await GetAsync<List<OrderDto>>("api/orders") ?? [];
    }

    public async Task CreateOrderAsync(int customerId, string description, string quantity, string unitPrice)
    {
        await PostAsync<object>("api/order-workflow", new
        {
            customerId,
            items = new[]
            {
                new
                {
                    description,
                    quantity,
                    unitPrice
                }
            }
        });
    }

    public async Task ConvertOrderToInvoiceAsync(int orderId)
    {
        await PostAsync<object>($"api/order-workflow/{orderId}/convert-to-invoice", new { });
    }

    public async Task<IReadOnlyList<PaymentDto>> GetPaymentsAsync()
    {
        return await GetAsync<List<PaymentDto>>("api/payments") ?? [];
    }

    public async Task CreatePaymentAsync(int? invoiceId, string amount, string method, string? reference)
    {
        await PostAsync<object>("api/payment-workflow", new
        {
            invoiceId,
            amount,
            method,
            reference
        });
    }

    public async Task<IReadOnlyList<StockMovementDto>> GetStockMovementsAsync()
    {
        return await GetAsync<List<StockMovementDto>>("api/stocks/movements") ?? [];
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync()
    {
        return await GetAsync<List<UserDto>>("api/users") ?? [];
    }

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync()
    {
        return await GetAsync<List<RoleDto>>("api/roles") ?? [];
    }

    public async Task<IReadOnlyList<PermissionDto>> GetPermissionsAsync()
    {
        return await GetAsync<List<PermissionDto>>("api/permissions") ?? [];
    }

    public async Task CreateRoleAsync(string name, string code)
    {
        await PostAsync<object>("api/roles", new { name, code });
    }

    public async Task CreatePermissionAsync(string name, string code)
    {
        await PostAsync<object>("api/permissions", new { name, code });
    }

    public async Task<CompanySettingsDto?> GetCompanySettingsAsync()
    {
        return await GetAsync<CompanySettingsDto>("api/settings/company");
    }

    public async Task<string> GetCompanySettingsJsonAsync()
    {
        return await _httpClient.GetStringAsync("api/settings/company");
    }

    public async Task<CompanySettingsDto?> UpdateCompanySettingsAsync(CompanySettingsDto settings)
    {
        using var response = await _httpClient.PatchAsJsonAsync("api/settings/company", settings);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<CompanySettingsDto>(_jsonOptions);
    }

    public async Task<string> GetRevenueReportJsonAsync()
    {
        return await _httpClient.GetStringAsync("api/reports/revenue");
    }

    public async Task<string> CreateApiTokenAsync(string name)
    {
        var result = await PostAsync<ApiTokenCreateResponse>("api/tokens", new { name });
        return result?.Token ?? "";
    }

    public async Task<string?> CreateGobdExportAsync(string from, string to)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/exports/gobd", new
        {
            from,
            to
        });

        await EnsureSuccessAsync(response);

        var bytes = await response.Content.ReadAsByteArrayAsync();
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                       ?? response.Content.Headers.ContentDisposition?.FileName
                       ?? $"gobd-export-{DateTime.Now:yyyyMMdd-HHmmss}.zip";

        fileName = fileName.Trim('"');

        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "KleinunternehmerExports"
        );

        Directory.CreateDirectory(directory);

        var path = Path.Combine(directory, fileName);
        await File.WriteAllBytesAsync(path, bytes);

        return path;
    }


    public async Task<UserDto?> CreateUserAsync(string email, string password, string displayName, bool isActive)
    {
        return await PostAsync<UserDto>("api/users", new
        {
            email,
            password,
            displayName,
            isActive
        });
    }

    public async Task AssignRoleToUserAsync(int userId, int roleId)
    {
        await PostAsync<object>($"api/access/users/{userId}/roles/{roleId}", new { });
    }

    public async Task RevokeRoleFromUserAsync(int userId, int roleId)
    {
        await DeleteAsync($"api/access/users/{userId}/roles/{roleId}");
    }

    public async Task AssignPermissionToUserAsync(int userId, int permissionId)
    {
        await PostAsync<object>($"api/access/users/{userId}/permissions/{permissionId}", new { });
    }

    public async Task RevokePermissionFromUserAsync(int userId, int permissionId)
    {
        await DeleteAsync($"api/access/users/{userId}/permissions/{permissionId}");
    }

    public async Task AssignPermissionToRoleAsync(int roleId, int permissionId)
    {
        await PostAsync<object>($"api/access/roles/{roleId}/permissions/{permissionId}", new { });
    }

    public async Task RevokePermissionFromRoleAsync(int roleId, int permissionId)
    {
        await DeleteAsync($"api/access/roles/{roleId}/permissions/{permissionId}");
    }

    public async Task<EffectivePermissionsResponse?> GetEffectivePermissionsAsync(int userId)
    {
        return await GetAsync<EffectivePermissionsResponse>($"api/users/{userId}/effective-permissions");
    }

    private async Task<T?> GetAsync<T>(string path)
    {
        using var response = await _httpClient.GetAsync(path);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
    }

    private async Task<T?> PostAsync<T>(string path, object payload)
    {
        using var response = await _httpClient.PostAsJsonAsync(path, payload);
        await EnsureSuccessAsync(response);

        if (response.Content.Headers.ContentLength == 0) return default;

        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
    }

    private async Task DeleteAsync(string path)
    {
        using var response = await _httpClient.DeleteAsync(path);
        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var body = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(body)) response.EnsureSuccessStatusCode();

        throw new InvalidOperationException(body);
    }
}