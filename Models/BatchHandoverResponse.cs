using System.Text.Json.Serialization;

namespace AssetManagement_FrontEnd.Models
{
    // Model cho API response mới
    public class BatchHandoverResponse
    {
        [JsonPropertyName("listBatches")]
        public List<BatchHandover> ListBatches { get; set; } = new();
        
        [JsonPropertyName("type")]
        public int Type { get; set; }
        
        [JsonPropertyName("status")]
        public int? Status { get; set; }
        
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

    public class BatchHandover
    {
        [JsonPropertyName("batchId")]
        public string BatchId { get; set; }
        
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        
        [JsonPropertyName("status")]
        public string Status { get; set; }
        
        [JsonPropertyName("transferType")]
        public string TransferType { get; set; }
        
        [JsonPropertyName("fromUserName")]
        public string? FromUserName { get; set; }
        
        [JsonPropertyName("toUserName")]
        public string? ToUserName { get; set; }
        
        [JsonPropertyName("fromDepartmentName")]
        public string? FromDepartmentName { get; set; }
        
        [JsonPropertyName("toDepartmentName")]
        public string? ToDepartmentName { get; set; }
        
        [JsonPropertyName("purpose")]
        public string? Purpose { get; set; }
        
        [JsonPropertyName("note")]
        public string? Note { get; set; }
        
        [JsonPropertyName("assetCount")]
        public int AssetCount { get; set; }
        
        [JsonPropertyName("assetsTransfer")]
        public List<AssetTransfer> AssetsTransfer { get; set; } = new();
    }

    public class AssetTransfer
    {
        [JsonPropertyName("transferId")]
        public int TransferId { get; set; }
        
        [JsonPropertyName("assetId")]
        public int AssetId { get; set; }
        
        [JsonPropertyName("assetCode")]
        public string AssetCode { get; set; }
        
        [JsonPropertyName("assetName")]
        public string AssetName { get; set; }
        
        [JsonPropertyName("assetStatus")]
        public string AssetStatus { get; set; }
    }
}