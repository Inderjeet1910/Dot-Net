using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        // GET: api/users
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAll()
        {
            _logger.LogInformation("Fetching all users.");
            var users = _userService.GetAll();
            return Ok(users);
        }

        // GET: api/users/1
        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            _logger.LogInformation("Fetching user with ID {Id}", id);
            var user = _userService.GetById(id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {Id} not found.", id);
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            return Ok(user);
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<User> Create([FromBody] User user)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid user data received.");
                return BadRequest(ModelState);
            }

            // Check for duplicate email
            var existing = _userService.GetAll().FirstOrDefault(u =>
                u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
                return Conflict(new { message = "A user with this email already exists." });

            var created = _userService.Add(user);
            _logger.LogInformation("Created new user with ID {Id}", created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/users/1
        [HttpPut("{id}")]
        public ActionResult<User> Update(int id, [FromBody] User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = _userService.Update(id, user);
            if (updated == null)
            {
                _logger.LogWarning("Update failed. User with ID {Id} not found.", id);
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            _logger.LogInformation("Updated user with ID {Id}", id);
            return Ok(updated);
        }

        // DELETE: api/users/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _userService.Delete(id);
            if (!deleted)
            {
                _logger.LogWarning("Delete failed. User with ID {Id} not found.", id);
                return NotFound(new { message = $"User with ID {id} not found." });
            }

            _logger.LogInformation("Deleted user with ID {Id}", id);
            return NoContent();
        }
    }
}