using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;
using UserService.Data;
using UserService.Models;

namespace UserService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IDatabase _redis;

        public UsersController(AppDbContext context, IConnectionMultiplexer redis)
        {
            _context = context;
            _redis = redis.GetDatabase();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            // Regarder dans le cache Redis
            var cached = await _redis.StringGetAsync("users:all");
            if (cached.HasValue)
            {
                var cachedUsers = JsonSerializer.Deserialize<List<User>>(cached.ToString());
                return Ok(cachedUsers);
            }

            // Si pas en cache, récupérer depuis la DB
            var users = await _context.Users.ToListAsync();
            await _redis.StringSetAsync("users:all", JsonSerializer.Serialize(users), TimeSpan.FromSeconds(30));
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return user;
        }

        [HttpPost]
        public async Task<ActionResult<User>> Create(User user)
        {
            user.CreatedAt = DateTime.UtcNow;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Invalide le cache
            await _redis.KeyDeleteAsync("users:all");

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            // Invalidate cache
            await _redis.KeyDeleteAsync("users:all");

            return NoContent();
        }
    }
}