using Microsoft.AspNetCore.Mvc;

namespace AccessControl.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private static List<User> Users = new()
        {
            new User { Id = 1, UserName = "admin", Role = "Admin", IsActive = true },
            new User { Id = 2, UserName = "user", Role = "User", IsActive = true }
        };

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = Users.FirstOrDefault(u => u.UserName == request.UserName);

            if (user == null)
                return Unauthorized("Invalid username");

            if (!user.IsActive)
                return Forbid("User is inactive");

            return Ok("Login success");
        }
    }
}
