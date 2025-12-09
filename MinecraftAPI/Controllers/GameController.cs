using Microsoft.AspNetCore.Mvc;
using MinecraftAPI.Data;
using MinecraftAPI.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;


namespace MinecraftAPI.Controllers
{
    [ApiController]
    [Route("api/game")]
    public class GameController : ControllerBase
    {
        private readonly GameDbContext _context;

        public GameController(GameDbContext context)
        {
            _context = context;
        }
        
        [HttpGet("players")]
        public IActionResult GetAllPlayers()
        {
            return Ok(_context.Players.ToList());
        }


        // 1️⃣ Tất cả tài nguyên
        [HttpGet("resources")]
        public IActionResult GetAllResources()
        {
            var data = _context.Items
                .Select(x => new { x.ItemId, x.Name, x.Price, x.Category })
                .ToList();

            return Ok(data);
        }

        // 2️⃣ Người chơi theo chế độ
       [HttpGet("players-by-mode")]
        public IActionResult GetPlayersByMode(int mode)
        {
            var players = _context.Players
                .Where(p => p.GameModeId == mode)
                .Select(p => new
                {
                    p.PlayerId,
                    p.Email,
                    p.ExperiencePoint,
                    p.GameModeId
                })
                .ToList();

            return Ok(players);
        }

        // 3️⃣ Vũ khí > 100 exp
        [HttpGet("weapons-over-100")]
        public IActionResult GetWeaponsOver100()
        {
            return Ok(_context.Items.Where(x => x.Category == "Weapon" && x.Price > 100).ToList());
        }

        // 4️⃣ Item mua được theo exp
        [HttpGet("buyable-items")]
        public IActionResult BuyableItems(int exp)
        {
            return Ok(_context.Items.Where(x => x.Price <= exp).ToList());
        }

        // 5️⃣ Item kim cương < 500
        [HttpGet("diamond-items")]
        public IActionResult DiamondItems()
        {
            return Ok(_context.Items.Where(x => x.Name.Contains("kim cương") && x.Price < 500).ToList());
        }

        // 6️⃣ Giao dịch theo player
        [HttpGet("transactions/{playerId}")]
        public IActionResult GetTransactions(int playerId)
        {
            return Ok(_context.Transactions.Where(x => x.PlayerId == playerId).OrderByDescending(x => x.CreatedAt).ToList());
        }

        // 7️⃣ Thêm item
        [HttpPost("add-item")]
        public IActionResult AddItem(Item item)
        {
            _context.Items.Add(item);
            _context.SaveChanges();
            return Ok("✅ Thêm item thành công");
        }

        // 8️⃣ Đổi mật khẩu
        [HttpPut("change-password")]
        public IActionResult ChangePassword(int playerId, string newPassword)
        {
            var player = _context.Players.Find(playerId);
            if (player == null) return NotFound();

            player.Password = newPassword;
            _context.SaveChanges();
            return Ok("✅ Đổi mật khẩu OK");
        }

        // 9️⃣ Top item bán chạy
        [HttpGet("top-items")]
        public IActionResult TopItems()
        {
            var data = _context.Transactions
                .Where(x => x.ItemId != null)
                .GroupBy(x => x.ItemId)
                .Select(g => new { ItemId = g.Key, TotalBuy = g.Count() })
                .OrderByDescending(x => x.TotalBuy)
                .ToList();

            return Ok(data);
        }

        // 🔟 Thống kê mua của player
        [HttpGet("player-purchase-count")]
        public IActionResult PlayerPurchaseCount()
        {
            var data = _context.Transactions
                .GroupBy(x => x.PlayerId)
                .Select(g => new { PlayerId = g.Key, TotalBuy = g.Count() })
                .ToList();

            return Ok(data);
        }
    }
}
