namespace AssetManagement_FrontEnd.Models;

public class AssetHistory
{
    public int HistoryID { get; set; }
    public DateTime ActionDate { get; set; }
    public string Descriptions { get; set; }
    public string AssetName { get; set; }
    public decimal OriginalValue { get; set; }
    public byte Status { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime CreatedTime { get; set; }
    public DateTime UpdatedTime { get; set; }
    public Asset Asset { get; set; }
    public int AssetAssetID { get; set; }
    public User User { get; set; }
    public int UserUserID { get; set; }
}
