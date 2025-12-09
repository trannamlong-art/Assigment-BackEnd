using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftAPI.Models;

[Table("GameMode")]
public class GameMode
{
    [Key]
    public int GameModeId { get; set; }
    public string Name { get; set; } = "";
}
