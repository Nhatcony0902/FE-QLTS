using System.ComponentModel.DataAnnotations;
namespace AssetManagement_FrontEnd.Models;

public class Category
{
    public int CategoryID { get; set; }
    [Required]
    public string CategoryName { get; set; }
    public string Description { get; set; }
    public DateTime CreatedTime { get; set; }
    public DateTime? UpdatedTime { get; set; }
    public string Status { get; set; }
    public List<AssetSummary> Assets { get; set; } = new();
}
