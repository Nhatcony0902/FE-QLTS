namespace AssetManagement_FrontEnd.Services.Category;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;

using AssetManagement_FrontEnd.Models;

public class CategoryService : ICategoryService
{
    private readonly HttpClient httpClient;
    public CategoryService(HttpClient http)
    {
        this.httpClient = http;
    }

    public async Task<ResultDeleteAndCreateResponse<Category>> CreateCategory(Category category)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync("api/Category", category);
            var result = await response.Content.ReadFromJsonAsync<ResultDeleteAndCreateResponse<Category>>();
            if (result != null)
            {
                if (!result.Success && result.Errors is JsonElement jsonErrors)
                {
                    if (jsonErrors.TryGetProperty("detail", out var detail))
                    {
                        result.Message = detail.GetString();
                    }
                }
                return result;
            }
            return new ResultDeleteAndCreateResponse<Category> { Success = false, Message = "Lỗi đọc dữ liệu" };
        }
        catch (Exception)
        {
            return new ResultDeleteAndCreateResponse<Category> { Success = false, Message = "Lỗi kết nối!" };
        }
    }

    public async Task<ResultDeleteAndCreateResponse<Category>> DeleteCategoryById(int id)
    {
        try
        {
            var response = await httpClient.DeleteAsync($"api/Category/{id}");
            var resultJson = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            bool success = resultJson.GetProperty("success").GetBoolean();
            string message = resultJson.GetProperty("message").GetString() ?? "Xóa thất bại";
            if (!success)
            {
                if (resultJson.TryGetProperty("errors", out var errors) &&
                    errors.ValueKind == System.Text.Json.JsonValueKind.Object &&
                    errors.TryGetProperty("detail", out var detail))
                {
                    message = detail.GetString() ?? message;
                }
            }
            return new ResultDeleteAndCreateResponse<Category>
            {
                Success = success,
                Message = message,
                Data = null
            };
        }
        catch (Exception)
        {
            return new ResultDeleteAndCreateResponse<Category>
            {
                Success = false,
                Message = "Lỗi kết nối server hoặc lỗi hệ thống"
            };
        }
    }

    public async Task<CategoryResponse> GetCategoriesAsync(int pageIndex, int pageSize, string search, string sortBy, bool desc)
    {
        try
        {
            var encodedSearch = Uri.EscapeDataString(search ?? "");
            var response = await httpClient.GetFromJsonAsync<CategoryResponse>($"api/Category/GetPageList?pageIndex={pageIndex}&pageSize={pageSize}&search={encodedSearch}&sortBy={sortBy}&desc={desc.ToString().ToLower()}");
            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi : {ex.Message}");
            return null;
        }
    }

    public async Task<ResultDeleteAndCreateResponse<Category>> UpdateCategoryById(Category category)
    {
        try
        {
            int statusInt = int.TryParse(category.Status, out var result) ? result : 0;
            var updatePayload = new
            {
                categoryName = category.CategoryName,
                description = category.Description,
                status = statusInt
            };

            var response = await httpClient.PutAsJsonAsync($"api/category/{category.CategoryID}", updatePayload);
            var resultHandle = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            bool success = resultHandle.GetProperty("success").GetBoolean();
            string message = resultHandle.GetProperty("message").GetString() ?? "Sửa loại tài sản thất bại";
            if (!success)
            {
                if (resultHandle.TryGetProperty("errors", out var errors) &&
                    errors.ValueKind == System.Text.Json.JsonValueKind.Object &&
                    errors.TryGetProperty("detail", out var detail))
                {
                    message = detail.GetString() ?? message;
                }
            }
            return new ResultDeleteAndCreateResponse<Category>
            {
                Success = success,
                Message = message,
                Data = success ? category : null
            };
        }
        catch (Exception)
        {
            return new ResultDeleteAndCreateResponse<Category>
            {
                Success = false,
                Message = "Lỗi kết nối server hoặc lỗi hệ thống"
            };
        }
    }

    public async Task<ResultDeleteAndCreateResponse<Category>> GetCategoryDetailById(Category category)
    {
        try
        {
            var response = await httpClient.GetAsync($"api/category/{category.CategoryID}");
            var resultHandle = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
            bool success = resultHandle.GetProperty("success").GetBoolean();
            string message = resultHandle.GetProperty("message").GetString() ?? "Lấy thông tin thất bại";

            if (success)
            {
                var dataJson = resultHandle.GetProperty("data").GetRawText();
                var categoryDetail = System.Text.Json.JsonSerializer.Deserialize<Category>(dataJson, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return new ResultDeleteAndCreateResponse<Category>
                {
                    Success = true,
                    Message = message,
                    Data = categoryDetail
                };
            }
            else
            {
                if (resultHandle.TryGetProperty("errors", out var errors) &&
                    errors.ValueKind == System.Text.Json.JsonValueKind.Object &&
                    errors.TryGetProperty("detail", out var detail))
                {
                    message = detail.GetString() ?? message;
                }

                return new ResultDeleteAndCreateResponse<Category>
                {
                    Success = false,
                    Message = message,
                    Data = null
                };
            }
        }
        catch (Exception)
        {
            return new ResultDeleteAndCreateResponse<Category>
            {
                Success = false,
                Message = "Lỗi kết nối server",
                Data = null
            };
        }
    }
}
