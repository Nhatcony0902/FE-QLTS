namespace AssetManagement_FrontEnd.Models;

public class AssetAssignment
{
    public int AssetAssignmentID { get; set; }
    public DateTime AssignDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public byte Status { get; set; }
    public string Description { get; set; }
    public User User { get; set; }
    public Asset Asset { get; set; }
    public int UserUserID { get; set; }
    public int AssetAsset { get; set; }
}
