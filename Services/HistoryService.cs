using System.Net.Http.Json;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Models;

namespace AssetManagement_FrontEnd.Services
{
    public class HistoryService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionStorageService _sessionStorage;
        private readonly AuthService _authService;

        public HistoryService(
            HttpClient httpClient,
            ISessionStorageService sessionStorage,
            AuthService authService)
        {
            _httpClient = httpClient;
            _sessionStorage = sessionStorage;
            _authService = authService;
        }

public async Task<AssetHistoryResponse?> GetAssetHistoryAsync(
    int pageIndex,
    int pageSize,
    string? searchName = null,
    string? actionType = null,
    CancellationToken token = default)
{
    await _authService.EnsureValidTokenAsync();
    
    // DEBUG: In ra URL
    var url = $"api/Asset/History?pageIndex={pageIndex}&pageSize={pageSize}";
    Console.WriteLine($"Calling API: {url}");

    if (!string.IsNullOrWhiteSpace(searchName))
        url += $"&searchName={Uri.EscapeDataString(searchName)}";

    if (!string.IsNullOrWhiteSpace(actionType))
        url += $"&actionType={Uri.EscapeDataString(actionType)}";

    try
    {
        var response = await _httpClient.GetFromJsonAsync<AssetHistoryResponse>(url, token);
        
        // DEBUG: In ra response
        Console.WriteLine($"API Response - Items: {response?.listAssetHistory?.Count}, Total: {response?.totalCount}");
        
        return response;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Lỗi AssetHistoryService: {ex.Message}");
        Console.WriteLine($"StackTrace: {ex.StackTrace}");
        return new AssetHistoryResponse
        {
            listAssetHistory = new List<History>(),
            pageIndex = pageIndex,
            pageSize = pageSize,
            totalCount = 0,
            totalPage = 0,
            hasPreviousPage = false,
            hasNextPage = false
        };
    }
}}
}