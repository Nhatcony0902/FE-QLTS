using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using AssetManagement_FrontEnd.Models;
using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components.Authorization;
using static AssetManagement_FrontEnd.Models.SelectDepartmemt;
namespace AssetManagement_FrontEnd.Services.Account;

public class AccountService : IAccountService
{
    private readonly HttpClient httpClient;
    private readonly ISessionStorageService _sessionStorage;

    public AccountService(HttpClient http, ISessionStorageService sessionStorage)
    {
        this.httpClient = http;
        _sessionStorage = sessionStorage;
    }

    public async Task<AccountResponse> GetAccountAsync(int pageIndex, int pageSize, string search)
    {
        try
        {
            var encodedSearch = Uri.EscapeDataString(search ?? "");
            var url = $"api/Auth/paged?search={encodedSearch}&pageIndex={pageIndex}&pageSize={pageSize}";

            var response = await httpClient.GetFromJsonAsync<AccountResponse>(url);
            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi GetAccount: {ex.Message}");
            return null;
        }
    }
    public async Task<User> CreateUser(User user)
    {
        try
        {
            var res = await httpClient.PostAsJsonAsync("api/Auth/Register", user);
            if (res.IsSuccessStatusCode)
            {
                return await res.Content.ReadFromJsonAsync<User>();
            }
            var errorData = await res.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            throw new Exception(errorData?["message"] ?? "Đăng ký không thành công");
        }
        catch (HttpRequestException)
        {
            throw new Exception("Lỗi kết nối máy chủ");
        }
        catch (Exception)
        {
            throw; 
        }
    }

    public async Task<bool> LockStatus(string id)
    {
        try
        {
            var url = $"api/Auth/{id}";
            var response = await httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetail = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[API Error Detail]: {errorDetail}");
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdateUserStatus(User user, int newStatus)
    {
        try
        {
            var url = $"api/Auth/update-user?id={user.UserID}";

            var requestPayload = new
            {
                username = user.Username,
                dateOfBirth = user.DateOfBirth,
                fullName = user.FullName,
                status = newStatus,
                address = user.Address,
                phoneNumber = user.PhoneNumber,
                email = user.Email ?? ""
            };

            var response = await httpClient.PatchAsJsonAsync(url, requestPayload);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetail = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[API Error Detail]: {errorDetail}");
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return false;
        }
    }

    public async Task<List<SelectDepartmemt.Department>> GetActiveDepartmentsAsync()
    {
        try
        {
            var url = "api/Department?pageIndex=1&pageSize=100";
            var response = await httpClient.GetFromJsonAsync<SelectDepartmemt.DepartmentResponse>(url);

            return response?.Items.Where(x => x.DepartmentStatus == 1).ToList()
                   ?? new List<SelectDepartmemt.Department>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi Department: {ex.Message}");
            return new List<SelectDepartmemt.Department>();
        }
    }

    public async Task<User> UpdateUserById(string id, User user)
    {
        try
        {
            var response = await httpClient.PatchAsJsonAsync($"api/Auth/update-user?id={id}", user);
            if (response.IsSuccessStatusCode)
            {
                var updatedUser = await response.Content.ReadFromJsonAsync<User>();
                return updatedUser;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception(errorContent);
            }
        }
        catch (HttpRequestException httpEx)
        {
            throw new Exception("Không thể kết nối đến máy chủ. Vui lòng kiểm tra mạng!");
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }


    private async Task<string?> GetUserIdFromTokenAsync()
    {
        try
        {
            var token = await _sessionStorage.GetItemAsync<string>("token");
            if (string.IsNullOrEmpty(token)) return null;

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var userId = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value
                         ?? jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            return userId;
        }
        catch
        {
            return null;
        }
    }

    public async Task<User> GetPersonalProfileAsync()
    {
        var userId = await GetUserIdFromTokenAsync();

        if (string.IsNullOrEmpty(userId))
        {
            throw new Exception("Phiên làm việc hết hạn, vui lòng đăng nhập lại.");
        }

        return await GetDetailUserById(userId);
    }

    public async Task<User> GetDetailUserById(string id)
    {
        try
        {
            var response = await httpClient.GetAsync($"api/Auth/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<User>();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new Exception("Không tìm thấy người dùng này trong hệ thống.");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Lỗi hệ thống ({response.StatusCode}): {error}");
            }
        }
        catch (HttpRequestException)
        {
            throw new Exception("Lỗi kết nối máy chủ, vui lòng kiểm tra mạng.");
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    public async Task<bool> ChangePasswordAsync(ChangePasswordRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/Auth/change-password", request);
        return response.IsSuccessStatusCode;
    }
}
