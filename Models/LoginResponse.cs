using System.Text.Json.Serialization; // Quan trọng: Phải có dòng này

namespace AssetManagement_FrontEnd.Models
{
    public class LoginResponse
    {
        public string Username { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public string? Message { get; set; }


        // Các trường này API hiện chưa trả về, nên để mặc định để tránh lỗi
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
    }
}
