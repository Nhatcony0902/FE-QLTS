using System.Net.Http.Json;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Models;
using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Services
{
    public class KivaRecoveryService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionStorageService _sessionStorage;
        private readonly AuthService _authService;

        public KivaRecoveryService(
            HttpClient httpClient,
            ISessionStorageService sessionStorage,
            AuthService authService)
        {
            _httpClient = httpClient;
            _sessionStorage = sessionStorage;
            _authService = authService;
        }

public async Task<ServiceResponse<RecoveryBatchResponse>> GetHandoverAsync(
    int pageIndex,
    int pageSize,
    int? status,
    CancellationToken token)
{
    await _authService.EnsureValidTokenAsync();

    var url = $"api/AssetPro/ListTransfer?pageIndex={pageIndex}&pageSize={pageSize}&type=2";
    if (status.HasValue)
        url += $"&status={status.Value}";

    try
    {
        var response = await _httpClient.GetFromJsonAsync<
            ServiceResponse<RecoveryBatchResponse>>(url, token);

        return response ?? new ServiceResponse<RecoveryBatchResponse>
        {
            success = true,
            data = new RecoveryBatchResponse()
        };
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return new ServiceResponse<RecoveryBatchResponse>
        {
            success = false,
            message = ex.Message
        };
    }
}


        public async Task<List<KivaDepartment>> GetDepartmentAsync()
{
    await _authService.EnsureValidTokenAsync();

    var response = await _httpClient.GetAsync(
        "api/Department?pageIndex=1&pageSize=100");

    var result = await HandleResponseAsync<PaginationResponse<KivaDepartment>>(response);
    return result.Items ?? new();
}


        public class PaginationResponse<T>
        {
            [JsonPropertyName("items")]
            public List<T> Items { get; set; } = new();

            [JsonPropertyName("totalCount")]
            public int TotalCount { get; set; }
        }

public async Task<List<DepartmentUser>> GetUsersByDepartmentAsync(int departmentId)
{
    await _authService.EnsureValidTokenAsync();

    var response = await _httpClient.GetAsync(
        $"api/Department/{departmentId}");

    var result = await HandleResponseAsync<DepartmentDetailResponse>(response);
    return result.Users ?? new();
}


        public class DepartmentDetailResponse
        {
            public int Id { get; set; }
            public string DepartmentName { get; set; }
            public List<DepartmentUser> Users { get; set; } = new();
        }

public async Task<List<AssetDto>> GetAllAssetsAsync()
{
    await _authService.EnsureValidTokenAsync();

    var response = await _httpClient.GetAsync("api/Asset/GetAll");
    var result = await HandleResponseAsync<ServiceResponse<List<AssetDto>>>(response);

    return result.success ? result.data ?? new() : new();
}


        // Method mới: Lấy tài sản theo departmentId
        public async Task<List<AssetDto>> GetAssetsByDepartmentAsync(int departmentId)
        {
            var allAssets = await GetAllAssetsAsync();
            return allAssets.Where(a => a.DepartmentId == departmentId).ToList();
        }

public async Task<AssetDto?> GetAssetByCodeAsync(string code)
{
    await _authService.EnsureValidTokenAsync();

    var response = await _httpClient.GetAsync($"api/Asset/{code}");
    var result = await HandleResponseAsync<ServiceResponse<AssetDto>>(response);

    return result.success ? result.data : null;
}


        public class AssetDto
        {
            [JsonPropertyName("assetId")]
            public int AssetId { get; set; }
            
            [JsonPropertyName("assetCode")]
            public string AssetCode { get; set; }
            
            [JsonPropertyName("assetName")]
            public string AssetName { get; set; }
            
            [JsonPropertyName("departmentId")]
            public int DepartmentId { get; set; }
            
            [JsonPropertyName("status")]
            public string Status { get; set; }
        }

// Thêm model mới cho request bàn giao nhiều tài sản
public class CreateMultipleHandoverRequest
{
    [JsonPropertyName("departmentId")]
    public int DepartmentId { get; set; }
    
    [JsonPropertyName("assetIds")]
    public List<int> AssetIds { get; set; } = new();
    
    [JsonPropertyName("toUserId")]
    public string ToUserId { get; set; }
    
    [JsonPropertyName("purpose")]
    public string Purpose { get; set; }
    
    [JsonPropertyName("note")]
    public string Note { get; set; }
}

// Thêm method mới vào KivaHandoverService class
public async Task<ServiceResponse<List<Handover>>> CreateMultipleHandoverAsync(
    CreateMultipleHandoverRequest request)
{
    await _authService.EnsureValidTokenAsync();

    var response = await _httpClient.PostAsJsonAsync(
        "api/AssetPro/CreateFormRecalls", request);

    return await HandleResponseAsync<ServiceResponse<List<Handover>>>(response);
}



public async Task<List<AssetDto>> GetAssetsByUserAsync(
    string userId,
    int pageIndex = 1,
    int pageSize = 100)
{
    await _authService.EnsureValidTokenAsync();

    var url =
        $"api/Asset/GetPageList" +
        $"?pageIndex={pageIndex}" +
        $"&pageSize={pageSize}" +
        $"&userId={userId}" +
        $"&desc=true";

    var response = await _httpClient.GetAsync(url);
    var result = await HandleResponseAsync<PagedResponse<AssetDto>>(response);

    return result.ListAsset ?? new();
}



// Thêm method mới vào KivaHandoverService class

public async Task<ServiceResponse<List<Handover>>> ProcessBatchApprovalAsync(
    string batchId,
    bool isApproved,
    string? rejectReason,
    CancellationToken token)
{
    await _authService.EnsureValidTokenAsync();

    var response = await _httpClient.PostAsJsonAsync(
        "/api/AssetPro/ProcessApprovals",
        new { batchId, isApproved, rejectReason },
        token);

    return await HandleResponseAsync<ServiceResponse<List<Handover>>>(response);
}


public class RecoveryBatchResponse
{
    [JsonPropertyName("listBatches")]
    public List<RecoveryBatchDto> ListBatches { get; set; } = new();

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }
}

public class RecoveryBatchDto
{
    public string BatchId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string FromDepartmentName { get; set; }
    public string FromUserName { get; set; }
    public string ToUserName { get; set; }
    public string Purpose { get; set; }
    public string Status { get; set; }
    public int AssetCount { get; set; }

    [JsonPropertyName("assetsTransfer")]
    public List<RecoveryAssetDto> AssetsTransfer { get; set; } = new();
}

public class RecoveryAssetDto
{
    public int TransferId { get; set; }
    public int AssetId { get; set; }
    public string AssetCode { get; set; }
    public string AssetName { get; set; }
}
private async Task<T> HandleResponseAsync<T>(HttpResponseMessage response)
{
    if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        throw new UnauthorizedAccessException("Tài khoản không có quyền để thực hiện");

    if (!response.IsSuccessStatusCode)
    {
        var error = await response.Content.ReadAsStringAsync();
        throw new Exception(error);
    }

    var result = await response.Content.ReadFromJsonAsync<T>();
    if (result == null)
        throw new Exception("Không nhận được phản hồi từ server");

    return result;
}


    }
}