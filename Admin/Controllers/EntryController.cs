using Admin.Data;
using Admin.Models;
using Gridify;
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
    public class EntryController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly UserManager<AppUser> _userManager;

        public EntryController(AppDbContext db, UserManager<AppUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpGet("query")]
        public async Task<ActionResult<IEnumerable<Entries>>> Get([FromQuery] GridifyQuery query)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            // Fix: Deconstruct QueryablePaging<Entries> to get the query, then call ToListAsync
            var queryablePaging = _db.Entries
                                     .AsNoTracking()
                                     .Where(e => e.UserId == userId)
                                     .GridifyQueryable(query);

            var entries = await queryablePaging.Query.ToListAsync();
            return entries;
        }

        // GET: api/entry
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Entries>>> Get()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            return await _db.Entries
                            .AsNoTracking()
                            .Where(e => e.UserId == userId)
                            .ToListAsync();
        }

        // GET: api/entry/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Entries>> GetById(string id)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var entry = await _db.Entries.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (entry is null)
                return NotFound();

            return entry;
        }

        // POST: api/entry
        [HttpPost]
        public async Task<ActionResult<Entries>> Post([FromBody] Entries model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            model.Id = Guid.NewGuid().ToString();
            model.UserId = userId;
            model.Created = DateTime.UtcNow;
            model.Updated = DateTime.UtcNow;

            _db.Entries.Add(model);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        // PUT: api/entry/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] Entries updated)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != updated.Id && !string.IsNullOrWhiteSpace(updated.Id))
                return BadRequest("Id in route does not match Id in body.");

            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var existing = await _db.Entries.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (existing is null)
                return NotFound();

            if (existing.UserId != userId)
                return Forbid();

            existing.Name = updated.Name;
            existing.Value = updated.Value;
            existing.Description = updated.Description;
            // Keep owner unchanged to prevent reassigning ownership
            existing.Updated = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/entry/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var existing = await _db.Entries.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (existing is null)
                return NotFound();

            if (existing.UserId != userId)
                return Forbid();

            _db.Entries.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Helper to get current user's id
        private string? GetCurrentUserId()
        {
            // Preferred: use UserManager to resolve the current user's id
            var id = _userManager.GetUserId(User);
            if (!string.IsNullOrWhiteSpace(id))
                return id;

            // Fallback: read NameIdentifier claim directly
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}