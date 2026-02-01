

namespace AssetManagement_FrontEnd.Models
{
    public class KivaAssetHistory
    {
        public int historyID { get; set; }
        public string actionType { get; set; } = string.Empty;
        public string descriptions { get; set; } = string.Empty;
        public DateTime actionDate { get; set; }

        public int status { get; set; }
        public int assetId { get; set; }

        public UserInfo? assignedToUser { get; set; }
        public UserInfo? createdByUser { get; set; }
    }

    public class UserInfo
    {
        public string id { get; set; } = string.Empty;
        public string username { get; set; } = string.Empty;
        public string? fullname { get; set; }
    }
}

