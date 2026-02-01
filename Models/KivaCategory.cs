namespace AssetManagement_FrontEnd.Models;

public class KivaCategory
{
    public int categoryId { get; set; }
    public string categoryName { get; set; } = string.Empty;
    public string? description { get; set; }
    public string? status { get; set; }
    public DateTime createdTime { get; set; }
    public DateTime? updatedTime { get; set; }
    public List<int> assetIds { get; set; } = new();
}