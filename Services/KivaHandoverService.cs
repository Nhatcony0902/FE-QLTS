using System.Net.Http.Json;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Models;
using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Services
{
    public class KivaHandoverService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionStorageService _sessionStorage;
        private readonly AuthService _authService;

        public KivaHandoverService(
            HttpClient httpClient,
            ISessionStorageService sessionStorage,
            AuthService authService)
        {
            _httpClient = httpClient;
            _sessionStorage = sessionStorage;
            _authService = authService;
        }

        public async Task<ServiceResponse<BatchHandoverResponse>> GetHandoverAsync(
            int pageIndex,
            int pageSize,
            int? status,
            CancellationToken token)
        {
            await _authService.EnsureValidTokenAsync();
            var url = $"api/AssetPro/ListTransfer?pageIndex={pageIndex}&pageSize={pageSize}&type=1";

            if (status.HasValue)
                url += $"&status={status.Value}";

            try
            {
                var httpResponse = await _httpClient.GetAsync(url, token);
                
                var response = await httpResponse.Content
                    .ReadFromJsonAsync<ServiceResponse<BatchHandoverResponse>>(cancellationToken: token);

                if (response?.success != true || response.data == null)
                {
                    return new ServiceResponse<BatchHandoverResponse>
                    {
                        success = true,
                        message = "Không có dữ liệu",
                        data = new BatchHandoverResponse
                        {
                            ListBatches = new List<BatchHandover>(),
                            TotalCount = 0
                        }
                    };
                }

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi HandoverService: {ex.Message}");
                return new ServiceResponse<BatchHandoverResponse>
                {
                    success = true,
                    message = "Không có dữ liệu",
                    data = new BatchHandoverResponse
                    {
                        ListBatches = new List<BatchHandover>(),
                        TotalCount = 0
                    }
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

        // ✅ THÊM XỬ LÝ LỖI 403
        public async Task<ServiceResponse<List<Handover>>> CreateMultipleHandoverAsync(CreateMultipleHandoverRequest request)
        {
            await _authService.EnsureValidTokenAsync();
            
            var response = await _httpClient.PostAsJsonAsync(
                "api/AssetPro/CreateFormHandovers", request);

            // 🔴 XỬ LÝ LỖI 403
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("Tài khoản không có quyền để thực hiện");
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Lỗi khi tạo phiếu bàn giao: {error}");
            }

            return await response.Content
                .ReadFromJsonAsync<ServiceResponse<List<Handover>>>()
                ?? new ServiceResponse<List<Handover>>();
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

                // 🔴 XỬ LÝ LỖI 403
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    throw new UnauthorizedAccessException("Tài khoản không có quyền để thực hiện");
                }

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Lỗi khi xử lý phê duyệt: {error}");
                }

                var result = await response.Content
                    .ReadFromJsonAsync<ServiceResponse<List<Handover>>>(cancellationToken: token);

                return result ?? new ServiceResponse<List<Handover>>
                {
                    success = false,
                    message = "Không nhận được phản hồi từ server"
                };
            }
            catch (UnauthorizedAccessException)
            {
                throw; // Ném lại exception để UI xử lý
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi ProcessBatchApprovalAsync: {ex.Message}");
                throw new Exception("Không thể kết nối tới server");
            }
        }

private async Task<T> HandleResponseAsync<T>(HttpResponseMessage response)
{
    if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
    {
        throw new UnauthorizedAccessException("Tài khoản không có quyền để thực hiện");
    }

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