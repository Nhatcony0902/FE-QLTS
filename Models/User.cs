using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace AssetManagement_FrontEnd.Models;

public class User
{
    [JsonPropertyName("id")]
    public string UserID { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? FullName { get; set; }
    [Required(ErrorMessage = "Email không được để trống!")]
    [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ!")]
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime UpdateTime { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public int? departmentId { get; set; }
    public Department? Department { get; set; }
    public string? Role { get; set; }
    // 1 là đang hoạt động , 0 là tài khoản bị khóa
    [JsonPropertyName("status")]
    public int Status { get; set; }
    public bool IsAdmin { get; set; }
}
