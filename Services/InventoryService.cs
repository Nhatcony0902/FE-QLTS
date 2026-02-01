using System.Net.Http.Json;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Models;
using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Services
{
    public class InventoryService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionStorageService _sessionStorage;
        private readonly AuthService _authService;

        public InventoryService(
            HttpClient httpClient,
            ISessionStorageService sessionStorage,
            AuthService authService)
        {
            _httpClient = httpClient;
            _sessionStorage = sessionStorage;
            _authService = authService;
        }

        public async Task<ServiceResponse<InventoryPaginationData>> GetInventoryPageAsync(
            int pageIndex,
            int pageSize,
            string? status,
            int? departmentId,
            CancellationToken token)
        {
            await _authService.EnsureValidTokenAsync();

            var url = $"api/Inventory?pageIndex={pageIndex}&pageSize={pageSize}";
            
            if (!string.IsNullOrEmpty(status))
            {
                // Chuyển đổi từ text sang số cho API
                var statusCode = status switch
                {
                    "Chưa kiểm kê" => "1",
                    "Chênh lệch" => "2",
                    "Khớp số liệu" => "3",
                    _ => status
                };
                url += $"&status={statusCode}";
            }

            if (departmentId.HasValue)
            {
                url += $"&departmentId={departmentId.Value}";
            }

            var response = await _httpClient
                .GetFromJsonAsync<ApiResponse<InventoryPaginationData>>(url, token);

            if (response == null || !response.Success)
            {
                return new ServiceResponse<InventoryPaginationData>
                {
                    success = false,
                    message = response?.Message
                };
            }

            return new ServiceResponse<InventoryPaginationData>
            {
                success = true,
                data = response.Data
            };
        }

        // Response wrapper từ API
        public class ApiResponse<T>
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }

            [JsonPropertyName("message")]
            public string? Message { get; set; }

            [JsonPropertyName("data")]
            public T? Data { get; set; }

            [JsonPropertyName("errors")]
            public object? Errors { get; set; }
        }

        // Pagination data structure
        public class InventoryPaginationData
        {
            [JsonPropertyName("listInventory")]
            public List<InventoryDto> ListInventory { get; set; } = new();

            [JsonPropertyName("pageIndex")]
            public int PageIndex { get; set; }

            [JsonPropertyName("pageSize")]
            public int PageSize { get; set; }

            [JsonPropertyName("totalPage")]
            public int TotalPage { get; set; }

            [JsonPropertyName("totalCount")]
            public int TotalCount { get; set; }

            [JsonPropertyName("hasPreviousPage")]
            public bool HasPreviousPage { get; set; }

            [JsonPropertyName("hasNextPage")]
            public bool HasNextPage { get; set; }
        }

        public class InventoryDto
        {
            [JsonPropertyName("inventoryId")]
            public int InventoryId { get; set; }

            [JsonPropertyName("planDate")]
            public DateTime PlanDate { get; set; }

            [JsonPropertyName("inventoryDate")]
            public DateTime InventoryDate { get; set; }

            [JsonPropertyName("bookQuantity")]
            public int BookQuantity { get; set; }

            [JsonPropertyName("actualQuantity")]
            public int ActualQuantity { get; set; }

            [JsonPropertyName("note")]
            public string? Note { get; set; }

            [JsonPropertyName("department")]
            public DepartmentInfo? Department { get; set; }

            [JsonPropertyName("user")]
            public UserInfo? User { get; set; }

            [JsonPropertyName("status")]
            public string? Status { get; set; }

            public int Difference => ActualQuantity - BookQuantity;
        }

        public class DepartmentInfo
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("departmentName")]
            public string DepartmentName { get; set; } = string.Empty;

            [JsonPropertyName("description")]
            public string? Description { get; set; }
        }

        public class UserInfo
        {
            [JsonPropertyName("id")]
            public string Id { get; set; } = string.Empty;

            [JsonPropertyName("username")]
            public string Username { get; set; } = string.Empty;

            [JsonPropertyName("fullname")]
            public string Fullname { get; set; } = string.Empty;

            [JsonPropertyName("role")]
            public string? Role { get; set; }
        }

        // Request để tạo phiếu kiểm kê
        public class CreateInventoryRequest
        {
            [JsonPropertyName("planDate")]
            public DateTime PlanDate { get; set; } = DateTime.Now;

            [JsonPropertyName("departmentId")]
            public int DepartmentId { get; set; }

            [JsonPropertyName("note")]
            public string? Note { get; set; }
        }

        // Request để cập nhật phiếu kiểm kê
        public class UpdateInventoryRequest
        {
            [JsonPropertyName("inventoryDate")]
            public DateTime InventoryDate { get; set; }

            [JsonPropertyName("bookQuantity")]
            public int BookQuantity { get; set; }

            [JsonPropertyName("actualQuantity")]
            public int ActualQuantity { get; set; }
        }

        // Method tạo phiếu kiểm kê
        public async Task<ServiceResponse<InventoryDto>> CreateInventoryAsync(
            CreateInventoryRequest request,
            CancellationToken token = default)
        {
            await _authService.EnsureValidTokenAsync();

            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "api/Inventory", request, token);

                var result = await response.Content
                    .ReadFromJsonAsync<ServiceResponse<InventoryDto>>(cancellationToken: token);

                return result ?? new ServiceResponse<InventoryDto>
                {
                    success = false,
                    message = "Không nhận được phản hồi từ server"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi CreateInventoryAsync: {ex.Message}");
                return new ServiceResponse<InventoryDto>
                {
                    success = false,
                    message = ex.Message
                };
            }
        }

        // Method cập nhật phiếu kiểm kê
        public async Task<bool> UpdateInventoryAsync(
            int inventoryId,
            UpdateInventoryRequest request)
        {
            await _authService.EnsureValidTokenAsync();

            try
            {
                var response = await _httpClient.PutAsJsonAsync(
                    $"api/Inventory/{inventoryId}", request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Lỗi UpdateInventoryAsync: {errorContent}");
                    return false;
                }

                var result = await response.Content
                    .ReadFromJsonAsync<ApiResponse<InventoryDto>>();

                return result?.Success ?? false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi UpdateInventoryAsync: {ex.Message}");
                return false;
            }
        }

        // Lấy danh sách bộ phận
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
    }
}