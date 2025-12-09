using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftAPI.Models;

[Table("Vehicle")]
public class Vehicle
{
    [Key]
    public int VehicleId { get; set; }
    public string Name { get; set; } = "";
    public int Price { get; set; }
    public int Speed { get; set; }
}
