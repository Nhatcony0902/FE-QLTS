using System.Net.Http.Json;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Models;
using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Services
{
    public class KivaTransferService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionStorageService _sessionStorage;
        private readonly AuthService _authService;

        public KivaTransferService(
            HttpClient httpClient,
            ISessionStorageService sessionStorage,
            AuthService authService)
        {
            _httpClient = httpClient;
            _sessionStorage = sessionStorage;
            _authService = authService;
        }

public async Task<ServiceResponse<TransferBatchResponse>> GetHandoverAsync(
    int pageIndex,
    int pageSize,
    int? status,
    CancellationToken token)
{
    await _authService.EnsureValidTokenAsync();

    var url = $"api/AssetPro/ListTransfer?pageIndex={pageIndex}&pageSize={pageSize}&type=3";
    if (status.HasValue)
        url += $"&status={status.Value}";

    try
    {
        return await _httpClient.GetFromJsonAsync<
            ServiceResponse<TransferBatchResponse>>(url, token)
            ?? new ServiceResponse<TransferBatchResponse>
            {
                success = true,
                data = new TransferBatchResponse()
            };
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return new ServiceResponse<TransferBatchResponse>
        {
            success = false,
            message = ex.Message
        };
    }
}


        public async Task<List<KivaDepartment>> GetDepartmentAsync()
        {
            await _authService.EnsureValidTokenAsync();
            var res = await _httpClient
                .GetFromJsonAsync<PaginationResponse<KivaDepartment>>(
                    "api/Department?pageIndex=1&pageSize=100");

            return res?.Items ?? new();
        }

        public class PaginationResponse<T>
        {
            [JsonPropertyName("items")]
            public List<T> Items { get; set; } = new();

            [JsonPropertyName("totalCount")]
            public int TotalCount { get; set; }
        }

        // Thêm method lấy chi tiết department với cả Users và Assets
        public async Task<DepartmentDetailResponse?> GetDepartmentDetailAsync(int departmentId)
        {
            await _authService.EnsureValidTokenAsync();
            var res = await _httpClient.GetFromJsonAsync<DepartmentDetailResponse>(
                $"api/Department/{departmentId}");

            return res;
        }

        public async Task<List<DepartmentUser>> GetUsersByDepartmentAsync(int departmentId)
        {
            await _authService.EnsureValidTokenAsync();
            var res = await _httpClient.GetFromJsonAsync<DepartmentDetailResponse>(
                $"api/Department/{departmentId}");

            return res?.Users ?? new();
        }

        public class DepartmentDetailResponse
        {
            public int Id { get; set; }
            public string DepartmentName { get; set; }
            public List<DepartmentUser> Users { get; set; } = new();
            public List<AssetDto> Assets { get; set; } = new();
        }

        public async Task<List<AssetDto>> GetAllAssetsAsync()
        {
            await _authService.EnsureValidTokenAsync();
            var res = await _httpClient.GetFromJsonAsync<ServiceResponse<List<AssetDto>>>(
                "api/Asset/GetAll");

            return res?.success == true ? res.data ?? new() : new();
        }

        public async Task<List<AssetDto>> GetAssetsByDepartmentAsync(int departmentId)
        {
            var allAssets = await GetAllAssetsAsync();
            return allAssets.Where(a => a.DepartmentId == departmentId).ToList();
        }

        public async Task<AssetDto?> GetAssetByCodeAsync(string code)
        {
            await _authService.EnsureValidTokenAsync();
            var res = await _httpClient.GetFromJsonAsync<ServiceResponse<AssetDto>>(
                $"api/Asset/{code}");

            return res?.success == true ? res.data : null;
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

        // Model cho request tạo nhiều phiếu điều chuyển
        public class CreateMultipleTransferRequest
        {
            [JsonPropertyName("assetIds")]
            public List<int> AssetIds { get; set; } = new();
            
            [JsonPropertyName("fromDepartmentId")]
            public int FromDepartmentId { get; set; }
            
            [JsonPropertyName("toDepartmentId")]
            public int ToDepartmentId { get; set; }
            
            [JsonPropertyName("note")]
            public string? Note { get; set; }
            
            [JsonPropertyName("purpose")]
            public string? Purpose { get; set; }
        }

        // Method tạo nhiều phiếu điều chuyển
        public async Task<ServiceResponse<List<Handover>>> CreateTransferAsync(CreateMultipleTransferRequest request)
        {
            await _authService.EnsureValidTokenAsync();
            var res = await _httpClient.PostAsJsonAsync(
                "api/AssetPro/CreateDepartmentFormTransfers", request);

            return await res.Content
                .ReadFromJsonAsync<ServiceResponse<List<Handover>>>()
                ?? new ServiceResponse<List<Handover>>();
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

            var res = await _httpClient
                .GetFromJsonAsync<PagedResponse<AssetDto>>(url);

            return res?.ListAsset ?? new();
        }

        public async Task<ServiceResponse<List<Handover>>> ProcessBatchApprovalAsync(
            string batchId,
            bool isApproved,
            string? rejectReason,
            CancellationToken token)
        {
            await _authService.EnsureValidTokenAsync();
            var url = "/api/AssetPro/ProcessApprovals";

            var body = new
            {
                batchId,
                isApproved,
                rejectReason
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync(url, body, token);
                var result = await response.Content
                    .ReadFromJsonAsync<ServiceResponse<List<Handover>>>(cancellationToken: token);
                
                return result ?? new ServiceResponse<List<Handover>>
                {
                    success = false,
                    message = "Không nhận được phản hồi từ server"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi ProcessBatchApprovalAsync: {ex.Message}");
                return new ServiceResponse<List<Handover>>
                {
                    success = false,
                    message = ex.Message
                };
            }
        }
public class TransferBatchResponse
{
    [JsonPropertyName("listBatches")]
    public List<TransferBatchDto> ListBatches { get; set; } = new();

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }
}

public class TransferBatchDto
{
    public string BatchId { get; set; }
    public DateTime CreatedAt { get; set; }

    public string FromDepartmentName { get; set; }
    public string ToDepartmentName { get; set; }

    public string Purpose { get; set; }
    public string Status { get; set; }
    public int AssetCount { get; set; }

    [JsonPropertyName("assetsTransfer")]
    public List<TransferAssetDto> AssetsTransfer { get; set; } = new();
}

public class TransferAssetDto
{
    public int TransferId { get; set; }
    public int AssetId { get; set; }
    public string AssetCode { get; set; }
    public string AssetName { get; set; }
}

    }
}