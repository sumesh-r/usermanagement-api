using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // For demo only: replace with EF Core DbContext in production.
        private static readonly List<User> users = new();

        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers(
            [FromQuery] string? department,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            if (page <= 0 || pageSize <= 0 || pageSize > 500)
                return BadRequest(new { error = "Invalid pagination parameters." });

            IEnumerable<User> query = users;

            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(u => string.Equals(u.Department, department, StringComparison.OrdinalIgnoreCase));

            var total = query.Count();
            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            Response.Headers["X-Total-Count"] = total.ToString();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public ActionResult<User> GetUser(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user is null) return NotFound(new { error = $"User {id} not found." });
            return Ok(user);
        }

        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User user)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            // Prevent duplicate emails
            if (users.Any(u => string.Equals(u.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
                return Conflict(new { error = "Email already exists." });

            user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var existing = users.FirstOrDefault(u => u.Id == id);
            if (existing is null) return NotFound(new { error = $"User {id} not found." });

            // Prevent email collision
            if (users.Any(u => u.Id != id &&
                               string.Equals(u.Email, updatedUser.Email, StringComparison.OrdinalIgnoreCase)))
                return Conflict(new { error = "Email already exists for another user." });

            existing.Name = updatedUser.Name;
            existing.Email = updatedUser.Email;
            existing.Department = updatedUser.Department;

            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteUser(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user is null) return NotFound(new { error = $"User {id} not found." });

            users.Remove(user);
            return NoContent();
        }
    }
}
