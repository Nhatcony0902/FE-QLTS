namespace AssetManagement_FrontEnd.Services.Category;
using AssetManagement_FrontEnd.Models;

public interface ICategoryService
{
    Task<CategoryResponse> GetCategoriesAsync(int pageIndex, int pageSize, string search, string sortBy, bool desc);
    Task<ResultDeleteAndCreateResponse<Category>> CreateCategory(Category category);
    Task<ResultDeleteAndCreateResponse<Category>> DeleteCategoryById(int id);
    Task<ResultDeleteAndCreateResponse<Category>> UpdateCategoryById(Category category);
    Task<ResultDeleteAndCreateResponse<Category>> GetCategoryDetailById(Category category);
}
