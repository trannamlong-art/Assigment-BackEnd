using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinecraftAPI.Models;

[Table("TransactionHistory")]
public class TransactionHistory
{
    [Key]
    public int TransactionId { get; set; }

    public int PlayerId { get; set; }
    public int? ItemId { get; set; }
    public int? VehicleId { get; set; }
    public DateTime CreatedAt { get; set; }
}
