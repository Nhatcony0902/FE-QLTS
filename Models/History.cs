using System;

namespace AssetManagement_FrontEnd.Models
{
public class History
{
    public int HistoryID { get; set; }
    public string ActionType { get; set; } = "";
    public string? Descriptions { get; set; }
    public DateTime ActionDate { get; set; }
    public string? AssetName { get; set; }
    public int Status { get; set; }
    public int AssetId { get; set; }
    public string? AssignedToUserId { get; set; }
    public CreatedByUser? CreatedByUser { get; set; }
}

    public class CreatedByUser
    {
        public string id { get; set; }
        public string username { get; set; }
        public string? fullname { get; set; }
        public string? role { get; set; }
    }

    public class AssetHistoryResponse
    {
        public List<History> listAssetHistory { get; set; }
        public string? searchName { get; set; }
        public string? actionType { get; set; }
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
        public int totalPage { get; set; }
        public int totalCount { get; set; }
        public bool hasPreviousPage { get; set; }
        public bool hasNextPage { get; set; }
    }
}