namespace AssetManagement_FrontEnd.Models;

public class Department
{
    public int DepartmentID { get; set; }
    public string DepartmentName { get; set; }
    public string Description { get; set; }
    public DateTime CreatedTime { get; set; }
    public DateTime UpdatedTime { get; set; }
    public byte Status { get; set; }
}
