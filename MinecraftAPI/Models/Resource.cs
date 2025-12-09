using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftAPI.Models;

[Table("Resource")]
public class Resource
{
    [Key]
    public int ResourceId { get; set; }
    public string ResourceName { get; set; } = "";
}
