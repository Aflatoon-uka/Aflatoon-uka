using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApexPOS.Backend.Data;
using ApexPOS.Shared.Models;

namespace ApexPOS.Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SyncController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SyncController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("push")]
        public async Task<IActionResult> PushChanges([FromBody] List<SyncLog> logs)
        {
            // Implementation for processing sync logs from offline clients
            return Ok(new { status = "Success" });
        }

        [HttpGet("pull")]
        public async Task<ActionResult<IEnumerable<Product>>> PullLatest()
        {
            return await _context.Products.ToListAsync();
        }
    }
}
