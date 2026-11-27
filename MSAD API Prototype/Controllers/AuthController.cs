using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MSAD_API_Prototype.Services;

namespace MSAD_API_Prototype.Controllers
{
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class VerifyCodeRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public class ResendVerificationRequest
    {
        public string Email { get; set; } = string.Empty;
    }

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private static readonly Regex CitEmailRegex = new(@"^[^\s@]+@cit\.edu$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private readonly AppDBContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _env;

        public AuthController(
            AppDBContext context,
            IPasswordHasher<User> passwordHasher,
            IEmailService emailService,
            IWebHostEnvironment env)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
            _env = env;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            var email = request.Email.Trim().ToLowerInvariant();
            if (!CitEmailRegex.IsMatch(email))
            {
                return BadRequest(new { message = "Only @cit.edu email addresses can register." });
            }

            if (request.Password.Length < 8)
            {
                return BadRequest(new { message = "Password must be at least 8 characters long." });
            }

            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

            if (existingUser != null && existingUser.IsEmailVerified)
            {
                return Conflict(new { message = "An account with this CIT-U email already exists. Please log in." });
            }

            var code = GenerateVerificationCode();
            var expiresAt = DateTime.UtcNow.AddMinutes(15);

            User user;
            if (existingUser != null)
            {
                user = existingUser;
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
                user.VerificationToken = code;
                user.VerificationTokenExpiresAt = expiresAt;
            }
            else
            {
                user = new User
                {
                    UserId = Guid.NewGuid(),
                    Email = email,
                    Role = UserRole.Student,
                    IsEmailVerified = false,
                    VerificationToken = code,
                    VerificationTokenExpiresAt = expiresAt
                };
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
                _context.Users.Add(user);
            }

            await _context.SaveChangesAsync();

            try
            {
                var emailResult = await _emailService.SendVerificationCodeAsync(user.Email, code);
                return Ok(new
                {
                    message = emailResult.SentViaSmtp
                        ? "Verification code sent. Please check your Outlook inbox."
                        : "Account created! SMTP is not configured yet — use the 6-digit code printed in the API console.",
                    email = user.Email,
                    sentViaSmtp = emailResult.SentViaSmtp,
                    devVerificationCode = !emailResult.SentViaSmtp && _env.IsDevelopment()
                        ? emailResult.VerificationCode
                        : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = $"Account was created, but sending the verification email failed: {ex.Message}"
                });
            }
        }

        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyCodeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Code))
            {
                return BadRequest(new { message = "Email and 6-digit verification code are required." });
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var code = request.Code.Trim();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

            if (user == null)
            {
                return NotFound(new { message = "No account found with that email address." });
            }

            if (user.IsEmailVerified)
            {
                return Ok(new
                {
                    message = "This email is already verified. You can log in now.",
                    userId = user.UserId,
                    email = user.Email,
                    role = user.Role.ToString()
                });
            }

            if (string.IsNullOrEmpty(user.VerificationToken) || user.VerificationToken != code)
            {
                return BadRequest(new { message = "Incorrect verification code. Please check your Outlook email and try again." });
            }

            if (user.VerificationTokenExpiresAt.HasValue && user.VerificationTokenExpiresAt.Value < DateTime.UtcNow)
            {
                return BadRequest(new { message = "Verification code has expired. Please request a new code." });
            }

            user.IsEmailVerified = true;
            user.VerificationToken = null;
            user.VerificationTokenExpiresAt = null;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Email verified! Your SwapSpot account is now active.",
                userId = user.UserId,
                email = user.Email,
                role = user.Role.ToString()
            });
        }

        [HttpPost("resend-verification")]
        public async Task<IActionResult> ResendVerification([FromBody] ResendVerificationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new { message = "Email is required." });
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

            if (user == null)
            {
                return NotFound(new { message = "No account found with that email address." });
            }

            if (user.IsEmailVerified)
            {
                return BadRequest(new { message = "This email is already verified. You can log in now." });
            }

            var code = GenerateVerificationCode();
            user.VerificationToken = code;
            user.VerificationTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);
            await _context.SaveChangesAsync();

            try
            {
                var emailResult = await _emailService.SendVerificationCodeAsync(user.Email, code);
                return Ok(new
                {
                    message = emailResult.SentViaSmtp
                        ? "A new 6-digit verification code has been sent to your Outlook inbox."
                        : "New verification code generated. Check the API console (SMTP not configured yet).",
                    email = user.Email,
                    sentViaSmtp = emailResult.SentViaSmtp,
                    devVerificationCode = !emailResult.SentViaSmtp && _env.IsDevelopment()
                        ? emailResult.VerificationCode
                        : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = $"Failed to send verification email: {ex.Message}"
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

            if (user == null || !VerifyPassword(user, request.Password, out var needsRehash))
            {
                return Unauthorized(new { message = "Incorrect email or password." });
            }

            if (!user.IsEmailVerified)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    message = "Please verify your CIT-U email before logging in. Enter the 6-digit code sent to your Outlook inbox.",
                    needsVerification = true
                });
            }

            if (needsRehash)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                userId = user.UserId,
                email = user.Email,
                role = user.Role.ToString() // Sends "Student", "StoreOwner", or "Admin"
            });
        }

        private bool VerifyPassword(User user, string providedPassword, out bool needsRehash)
        {
            needsRehash = false;
            try
            {
                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, providedPassword);
                if (result == PasswordVerificationResult.Success)
                {
                    return true;
                }

                if (result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    needsRehash = true;
                    return true;
                }
            }
            catch (FormatException)
            {
                // Fall back to legacy plain-text seeded password check and upgrade it to a hash on login.
                if (user.PasswordHash == providedPassword)
                {
                    needsRehash = true;
                    return true;
                }
            }

            return false;
        }

        private static string GenerateVerificationCode()
        {
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }
    }
}
