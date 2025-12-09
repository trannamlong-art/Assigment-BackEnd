using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftAPI.Models;

[Table("Item")] // ✅ MAP CHUẨN VỀ TÊN BẢNG SQL
public class Item
{
    [Key]
    public int ItemId { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int Price { get; set; }
    public string Category { get; set; } = "";
}
