namespace AssetManagement_FrontEnd.Models;

public class SelectDepartmemt
{
    public class DepartmentResponse
    {
        public List<Department> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int TotalPage { get; set; }
    }

    public class Department
    {
        public int Id { get; set; } 
        public string DepartmentName { get; set; } = string.Empty;
        public int DepartmentStatus { get; set; } 
    }
}
