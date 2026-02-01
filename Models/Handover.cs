using System.Text.Json.Serialization;
namespace AssetManagement_FrontEnd.Models;

public class Handover
{
    public int TransferId { get; set; }
    public int AssetId { get; set; }
[JsonPropertyName("batchId")]
public string? BatchId { get; set; }
    
    // Nested objects từ API - SỬA LẠI ĐỂ MAPPING ĐÚNG VỚI API
    public Asset? Asset { get; set; }
    
    [JsonPropertyName("toDepartment")]
    public Department? ToDepartment { get; set; }
    
    [JsonPropertyName("fromDepartment")]
    public Department? FromDepartment { get; set; }
    
    // Property computed để tương thích với code cũ
    [JsonIgnore]
    public Department? Department => ToDepartment ?? FromDepartment;
    
    public User? FromUser { get; set; }
    public User? ToUser { get; set; }
    public User? CreatedByUser { get; set; }
    public User? ApprovedByUser { get; set; }

    public string? TransferType { get; set; }
    public string? Status { get; set; }
    public string? FromUserId { get; set; }
    public int DepartmentId { get; set; }  
    public string? ToUserId { get; set; }
    public string? CreatedByUserId { get; set; }
    public string? ApprovedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }

    public string? RejectReason { get; set; }
    public string? Note { get; set; }
    public string? Purpose { get; set; }
}

public class HandoverAsset
{
    [JsonPropertyName("assetId")]
    public int AssetId { get; set; }

    [JsonPropertyName("assetCode")]
    public string? AssetCode { get; set; }

    [JsonPropertyName("assetName")]
    public string? assetName { get; set; }
}

public class HandoverDepartment
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("departmentName")]
    public string? DepartmentName { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

public class HandoverUser
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("fullname")]
    public string? Fullname { get; set; }

    [JsonPropertyName("FullName")]
    public string? FullName { get; set; }
}