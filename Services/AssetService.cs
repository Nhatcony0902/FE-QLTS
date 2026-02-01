using System.Net.Http.Json;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Models;
using System.Text.Json.Serialization;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace AssetManagement_FrontEnd.Services
{
    public class AssetService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionStorageService _sessionStorage;
        private readonly AuthService _authService;
        private readonly AuthenticationStateProvider _authStateProvider;

        public AssetService(
            HttpClient httpClient,
            ISessionStorageService sessionStorage,
            AuthService authService,
            AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _sessionStorage = sessionStorage;
            _authService = authService;
            _authStateProvider = authStateProvider;
        }

        // Phương thức lấy userId từ claims
        private async Task<string?> GetCurrentUserIdAsync()
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            
            // Lấy userId từ claim (có thể là "sub", "nameid", hoặc claim khác tùy cấu trúc JWT của bạn)
            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                ?? user.FindFirst("sub")?.Value
                ?? user.FindFirst("userId")?.Value;
        }

        // Kiểm tra role Admin
        private async Task<bool> IsAdminAsync()
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            return authState.User.IsInRole("Admin");
        }

        public async Task<PagedResponse<Asset>> GetAssetAsync(
            int pageIndex,
            int pageSize,
            string? searchString,
            int? status,
            int? categoryId,
            int? departmentId,
            string? filterUserId, // Thêm tham số lọc theo userId
            CancellationToken token)
        {
            await _authService.EnsureValidTokenAsync();
            var url = $"/api/Asset/GetPageList?pageIndex={pageIndex}&pageSize={pageSize}";

            if (!string.IsNullOrWhiteSpace(searchString))
                url += $"&searchName={Uri.EscapeDataString(searchString)}";

            if (status.HasValue)
                url += $"&status={status.Value}";

            // 2. Thêm logic nối chuỗi categoryId cho URL
            if (categoryId.HasValue)
                url += $"&categoryId={categoryId.Value}";

            if (departmentId.HasValue)
                url += $"&departmentId={departmentId.Value}";

            // 3. Thêm logic lọc theo userId từ dropdown (chỉ Admin mới có quyền lọc)
            if (await IsAdminAsync() && !string.IsNullOrWhiteSpace(filterUserId))
            {
                url += $"&userId={filterUserId}";
            }
            // Nếu không phải Admin, thêm userId hiện tại vào query
            else if (!await IsAdminAsync())
            {
                var userId = await GetCurrentUserIdAsync();
                if (!string.IsNullOrEmpty(userId))
                {
                    url += $"&userId={userId}";
                }
            }

            var response = await _httpClient
                .GetFromJsonAsync<PagedResponse<Asset>>(url, token);

            return response ?? new PagedResponse<Asset>();
        }

        public async Task<Asset?> CreateAssetAsync(Asset newPost)
        {
            try
            {
                await _authService.EnsureValidTokenAsync();
                var response = await _httpClient.PostAsJsonAsync("/api/Asset", newPost);
                
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Asset>();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Lỗi API Create (Status {response.StatusCode}): {error}");
                }
            }
            catch (Exception ex) 
            { 
                Console.WriteLine($"Lỗi hệ thống khi Create: {ex.Message}"); 
            }
            return null;
        }

        private readonly Dictionary<string, int> _statusToInt = new()
        {
            { "Sẵn sàng", 1 },
            { "Đang sử dụng", 2 },
            { "Hỏng hóc", 3 },
            { "Thanh lý", 4 },
            { "Mất", 0 }
        };

        private int MapStatusToInt(string status)
        {
            if (int.TryParse(status, out var result))
            {
                return result;
            }

            if (_statusToInt.TryGetValue(status, out var mapped))
            {
                return mapped;
            }

            Console.WriteLine($"⚠️ Không tìm thấy mapping cho status: '{status}'");
            return 2;
        }

        public async Task<(bool success, string errorMessage)> UpdateAssetAsync(int id, Asset asset)
        {
            var requestBody = new UpdateAssetRequest
            {
                assetName = asset.assetName,
                originalValue = asset.originalValue,
                purchaseDate = asset.purchaseDate,
                manufactureYear = asset.manufactureYear,
                descriptions = asset.descriptions,
                unit = asset.unit,
                status = MapStatusToInt(asset.status),
                note = asset.note,
                imageAsset = asset.imageAsset,
                categoryId = asset.categoryId,
                departmentId = asset.departmentId
            };

            await _authService.EnsureValidTokenAsync();
            var response = await _httpClient.PatchAsJsonAsync(
                $"api/Asset/{id}",
                requestBody
            );

            if (response.IsSuccessStatusCode)
            {
                return (true, string.Empty);
            }
            else
            {
                try
                {
                    var errorResponse = await response.Content.ReadFromJsonAsync<ServiceResponse<object>>();
                    var errorMessage = errorResponse?.errors?.detail ?? errorResponse?.message ?? "Cập nhật thất bại!";
                    return (false, errorMessage);
                }
                catch
                {
                    return (false, "Cập nhật thất bại!");
                }
            }
        }

        public async Task<List<KivaAssetHistory>> GetAssetHistoryAsync(int assetId)
        {
            try
            {
                await _authService.EnsureValidTokenAsync();

                var res = await _httpClient.GetFromJsonAsync<
                    ServiceResponse<List<KivaAssetHistory>>
                >($"api/Asset/History/{assetId}");

                return res?.data ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lấy lịch sử tài sản {assetId}: {ex.Message}");
                return new();
            }
        }

        public async Task<bool> DeleteAssetAsync(int id)
        {
            try
            {
                await _authService.EnsureValidTokenAsync();
                var response = await _httpClient.DeleteAsync($"api/Asset/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xoá tài sản {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<Asset?> GetAssetByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ServiceResponse<Asset>>($"api/Asset/{id}");
                
                if (response != null && response.success)
                {
                    return response.data;
                }
            }
            catch (Exception ex) 
            { 
                Console.WriteLine($"Lỗi khi lấy chi tiết tài sản {id}: {ex.Message}"); 
            }
            return null;
        }

        public async Task<List<KivaDepartment>> GetDepartmentAsync()
        {
            var res = await _httpClient
                .GetFromJsonAsync<PaginationResponse<KivaDepartment>>(
                    "api/Department?pageIndex=1&pageSize=100");

            return res?.Items ?? new();
        }

        public async Task<List<KivaCategory>> GetCategoriesAsync()
        {
            var res = await _httpClient.GetFromJsonAsync<
                ServiceResponse<List<KivaCategory>>
            >("api/Category/GetAllCategory");

            return res?.data ?? new();
        }

        // Thêm phương thức lấy danh sách người dùng
        public async Task<List<KivaUser>> GetUsersAsync()
        {
            try
            {
                await _authService.EnsureValidTokenAsync();
                var res = await _httpClient.GetFromJsonAsync<List<KivaUser>>("api/Auth");
                
                // Chỉ lấy những user có status = 1 (đang hoạt động)
                return res?.Where(u => u.status == 1).ToList() ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy danh sách người dùng: {ex.Message}");
                return new();
            }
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