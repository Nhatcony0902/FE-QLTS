using System.Net.Http.Json;
using Blazored.SessionStorage;
using AssetManagement_FrontEnd.Models;
using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Services
{
    public class DepartmentService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionStorageService _sessionStorage;
        private readonly AuthService _authService;

    public DepartmentService(
        HttpClient httpClient,
        ISessionStorageService sessionStorage,
        AuthService authService)
    {
        _httpClient = httpClient;
        _sessionStorage = sessionStorage;
        _authService = authService;
    }


    public async Task<ResponseDepartment<KivaDepartment>> GetDepartmentAsync(
        int pageIndex,
        int pageSize,
        CancellationToken token)
    {
        await _authService.EnsureValidTokenAsync();
        var url = $"api/Department?pageIndex={pageIndex}&pageSize={pageSize}";


        try
        {
            var response = await _httpClient.GetFromJsonAsync<ResponseDepartment<KivaDepartment>>(url, token);
            return response ?? new ResponseDepartment<KivaDepartment>();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            throw;
        }

    }


    public async Task<KivaDepartment?> CreateDepartmentAsync(KivaDepartment newPost)
    {
        await _authService.EnsureValidTokenAsync();

        var response = await _httpClient.PostAsJsonAsync("api/Department", newPost);

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            throw new UnauthorizedAccessException("Tài khoản không có quyền để thực hiện");
        }

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Lỗi khi thêm bộ phận: {error}");
        }

        return await response.Content.ReadFromJsonAsync<KivaDepartment>();
    }

    public async Task<KivaDepartment?> UpdateDepartmentAsync(int id, KivaDepartment updatedDepartment)
    {
        await _authService.EnsureValidTokenAsync();

        var response = await _httpClient.PutAsJsonAsync(
            $"api/Department/{id}", updatedDepartment);

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            throw new UnauthorizedAccessException("Tài khoản không có quyền để thực hiện");
        }

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Lỗi khi cập nhật bộ phận: {error}");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            return updatedDepartment;

        return await response.Content.ReadFromJsonAsync<KivaDepartment>();
    }


    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        await _authService.EnsureValidTokenAsync();

        var response = await _httpClient.DeleteAsync($"api/Department/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            throw new UnauthorizedAccessException("Tài khoản không có quyền để thực hiện");
        }

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Lỗi khi xóa bộ phận: {error}");
        }

        return true;
    }

        public async Task<KivaDepartment?> GetDepartmentByIdAsync(int id)
        {
            try
            {
                // Phải đọc theo cấu trúc có chứa trường "data"
                await _authService.EnsureValidTokenAsync();
                var response = await _httpClient.GetFromJsonAsync<ServiceResponse<KivaDepartment>>($"api/Department/{id}");
                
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

    }
}