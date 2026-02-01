using System.Text.Json.Serialization;
namespace AssetManagement_FrontEnd.Models;

public class AccountResponse
{
    [JsonPropertyName("items")] 
    public List<User> Items { get; set; } = new();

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
