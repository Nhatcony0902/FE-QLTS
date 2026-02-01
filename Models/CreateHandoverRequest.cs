namespace AssetManagement_FrontEnd.Models;

public class CreateHandoverRequest
{
    public int DepartmentId { get; set; }
    public int fromDepartmentId { get; set; }
    public int ToDepartmentId { get; set; }
    public int AssetId { get; set; }
    public string ToUserId { get; set; }
    public string Purpose { get; set; }
    public string Note { get; set; }
}
