using System.Net.Http.Json;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Models;
using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Services
{
    public class HandoverService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionStorageService _sessionStorage;
        private readonly AuthService _authService;

        public HandoverService(
            HttpClient httpClient,
            ISessionStorageService sessionStorage,
            AuthService authService)
        {
            _httpClient = httpClient;
            _sessionStorage = sessionStorage;
            _authService = authService;
        }

        public async Task<ServiceResponse<PagedResponse<Handover>>> GetHandoverAsync(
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
                    .ReadFromJsonAsync<ServiceResponse<PagedResponse<Handover>>>(cancellationToken: token);

                if (response?.success != true || response.data == null)
                {
                    return new ServiceResponse<PagedResponse<Handover>>
                    {
                        success = true,
                        message = "Không có dữ liệu",
                        data = new PagedResponse<Handover>
                        {
                            ListAsset = new List<Handover>(),
                            TotalCount = 0
                        }
                    };
                }

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi HandoverService: {ex.Message}");
                return new ServiceResponse<PagedResponse<Handover>>
                {
                    success = true,
                    message = "Không có dữ liệu",
                    data = new PagedResponse<Handover>
                    {
                        ListAsset = new List<Handover>(),
                        TotalCount = 0
                    }
                };
            }
        }

        public async Task<ServiceResponse<object?>> CreateHandoverAsync(CreateHandoverRequest request)
        {
            await _authService.EnsureValidTokenAsync();

            var response = await _httpClient.PostAsJsonAsync(
                "api/AssetPro/CreateFormHandover", request);

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                throw new UnauthorizedAccessException("Bạn không có quyền tạo phiếu bàn giao");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Lỗi tạo phiếu bàn giao: {error}");
            }

            return await response.Content.ReadFromJsonAsync<ServiceResponse<object?>>()
                ?? new ServiceResponse<object?>();
        }


        public async Task<ServiceResponse<Handover>> ProcessApprovalAsync(
            int transferId,
            bool isApproved,
            string? rejectReason,
            CancellationToken token)
        {
            await _authService.EnsureValidTokenAsync();
            var url = $"/api/AssetPro/ProcessApproval?transfer={transferId}";

            

            var body = new
            {
                isApproved,
                rejectReason
            };

            var response = await _httpClient.PostAsJsonAsync(url, body, token);
            return await response.Content.ReadFromJsonAsync<ServiceResponse<Handover>>();
            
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
        }

        // Method mới: Lấy tất cả tài sản
        public async Task<List<AssetDto>> GetAllAssetsAsync()
        {
            await _authService.EnsureValidTokenAsync();
            var res = await _httpClient.GetFromJsonAsync<ServiceResponse<List<AssetDto>>>(
                "api/Asset/GetAll");

            return res?.success == true ? res.data ?? new() : new();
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
    }
}