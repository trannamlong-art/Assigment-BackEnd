using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftAPI.Models;

[Table("Player")] // ✅ MAP CHUẨN TÊN BẢNG SQL
public class Player
{
    [Key]
    public int PlayerId { get; set; }

    public string Email { get; set; } = "";

    public string Password { get; set; } = "";

    public int ExperiencePoint { get; set; }

    public int GameModeId { get; set; }
}
