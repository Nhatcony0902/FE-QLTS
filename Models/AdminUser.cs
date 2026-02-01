namespace AssetManagement_FrontEnd.Models
{
    public class AdminUser
    {
        public string Id { get; set; } = "";
        public string Username { get; set; } = "";
        public string? Fullname { get; set; }
        public string? Email { get; set; }
        public string Role { get; set; } = "";
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public List<string> Permissions { get; set; } = new();
    }
}