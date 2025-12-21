using Admin.Data;
using Admin.Models;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Admin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LogController : ControllerBase
    {
        private readonly AppDbContext _db;

        public LogController(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// List all the logs for the authenticated user
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Logs>>> Get()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var logs = await _db.Logs
                                .AsNoTracking()
                                .Where(e => e.UserId == userId)
                                .ToListAsync();

            return logs;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Entries>> GetById(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var logs = await _db.Entries.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (logs is null)
                return NotFound();

            return logs;
        }

        /// <summary>
        /// Log Type: 0 = Information, 1 = Warning, 3 = Debug, 4 = Error, 5 = Critical
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<Logs>> Post([FromBody] Logs log)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            if (log is null)
                return BadRequest();

            log.UserId = userId;
            log.Id = Guid.NewGuid().ToString();
            log.Created = DateTime.UtcNow;

            _db.Logs.Add(log);
            await _db.SaveChangesAsync();

            return Ok(log);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var log = await _db.Logs.FirstOrDefaultAsync(l => l.Id == id && l.UserId == userId);
            if (log is null)
                return NotFound();

            _db.Logs.Remove(log);
            await _db.SaveChangesAsync();

            var response = new
            {
                Status = "Deleted"
            };

            return Ok(response);
        }
    }
}
