using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Models;

public class CategoryResponse
{
    public List<Category> ListAsset { get; set; } = new();
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalPage { get; set; }
    public int TotalCount { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
}
