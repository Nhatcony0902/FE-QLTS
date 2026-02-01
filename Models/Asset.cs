using System.Text.Json;
namespace AssetManagement_FrontEnd.Models
{
    public class Asset
    {
        public int assetId { get; set; }
        public string assetCode { get; set; }
        public string assetName { get; set; }
        public decimal originalValue { get; set; }
        public DateTime? purchaseDate { get; set; }
        public int? manufactureYear { get; set; }
        public string descriptions { get; set; }
        public string unit { get; set; }
        public string status { get; set; }
  

        public string note { get; set; }
        public string? imageAsset { get; set; }
        public DateTime? createdTime { get; set; }
        public DateTime? updatedTime { get; set; }
        public int categoryId { get; set; }
        public int departmentId { get; set; }
        public string? userId { get; set; }


        // Bổ sung các class liên quan để map với JSON
        public Category category { get; set; }
        public KivaDepartment department { get; set; }
        public User user { get; set; }
        public override bool Equals(object obj)
        {
            if (obj is not Asset other)
                return false;

            return assetId == other.assetId;
        }

        public override int GetHashCode()
        {
            return assetId.GetHashCode();
        }
    }
public class UpdateAssetRequest
{
    public string assetName { get; set; }
    public decimal originalValue { get; set; }
    public DateTime? purchaseDate { get; set; }
    public int? manufactureYear { get; set; }
    public string descriptions { get; set; }
    public string unit { get; set; }
    public int? status { get; set; }  // ← INT khi PATCH
    public string note { get; set; }
    public string imageAsset { get; set; }
    public int categoryId { get; set; }
    public int departmentId { get; set; }
}
}

