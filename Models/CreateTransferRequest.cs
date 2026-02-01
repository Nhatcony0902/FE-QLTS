using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Models;

public class CreateTransferRequest
{
    [JsonPropertyName("assetId")]
    public int AssetId { get; set; }

    [JsonPropertyName("fromDepartmentId")]
    public int FromDepartmentId { get; set; }

    [JsonPropertyName("toDepartmentId")]
    public int ToDepartmentId { get; set; }

    [JsonPropertyName("note")]
    public string? Note { get; set; }

    [JsonPropertyName("purpose")]
    public string? Purpose { get; set; }
}