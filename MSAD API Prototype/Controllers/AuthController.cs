using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MSAD_API_Prototype.Controllers
{
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    
    }




    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDBContext _context;
        public AuthController(AppDBContext context)
        {
            _context = context;


        }

        [HttpPost("login")]//Receives a login attempt and handles authorization
        public async Task<IActionResult>Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            var email = request.Email.Trim().ToLower();
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

            //Plain-text comparison is temporary for the prototype; swap in BCrypt hashing later.
            if (user == null || user.PasswordHash != request.Password)
            {
                return Unauthorized(new { message = "Incorrect email or password." });
            }

            return Ok(new
            {
                userId = user.UserId,
                email = user.Email,
                role = user.Role.ToString() // Sends "Student", "StoreOwner", or "Admin"
            });

        }

    }

 


}
