using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MSAD_API_Prototype.Services;

namespace MSAD_API_Prototype.Controllers
{
    public class UpdateUserRoleRequest
    {
        public string Role { get; set; } = string.Empty;
    }

    // Controller for Admin dashboard operations: live stats, shop approvals, and user role management.
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDBContext _context;
        private readonly IEmailService _emailService;

        public AdminController(AppDBContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET /api/Admin/overview
        // Used to load live platform stats (Users, Listings, Transactions) and Pending Shops for Admin.js.
        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var activeMembers = await _context.Users.CountAsync(u => u.IsEmailVerified);
            var totalMembers = await _context.Users.CountAsync();
            var liveListings = await _context.Listings.CountAsync(l => l.StockQuantity > 0);
            var totalTransactions = await _context.Transactions.CountAsync();

            var pendingShops = await _context.Shops
                .Include(s => s.Owner)
                .Where(s => s.Status == ShopState.Pending)
                .Select(s => new
                {
                    s.ShopId,
                    s.ShopName,
                    s.OwnerId,
                    OwnerEmail = s.Owner != null ? s.Owner.Email : string.Empty,
                    Status = s.Status.ToString()
                })
                .ToListAsync();

            return Ok(new
            {
                activeMembers,
                totalMembers,
                liveListings,
                totalTransactions,
                pendingShops
            });
        }

        // PATCH /api/Admin/shops/{shopId}/approve
        // Used to approve a pending org shop (Shops table), promote its owner to StoreOwner (Users table), and email them.
        [HttpPatch("shops/{shopId:guid}/approve")]
        public async Task<IActionResult> ApproveShop(Guid shopId)
        {
            var shop = await _context.Shops
                .Include(s => s.Owner)
                .FirstOrDefaultAsync(s => s.ShopId == shopId);

            if (shop == null)
            {
                return NotFound(new { message = "Shop application not found." });
            }

            shop.Status = ShopState.Approved;

            var oldRole = shop.Owner?.Role.ToString() ?? "Student";
            if (shop.Owner != null && shop.Owner.Role == UserRole.Student)
            {
                shop.Owner.Role = UserRole.StoreOwner;
            }

            await _context.SaveChangesAsync();

            if (shop.Owner != null && oldRole != shop.Owner.Role.ToString())
            {
                try
                {
                    await _emailService.SendRoleChangeEmailAsync(shop.Owner.Email, oldRole, shop.Owner.Role.ToString());
                }
                catch
                {
                    // Don't fail the approval if email delivery has a transient SMTP error.
                }
            }

            return Ok(new
            {
                message = $"{shop.ShopName} has been approved.",
                shopId = shop.ShopId,
                status = shop.Status.ToString()
            });
        }

        // DELETE /api/Admin/shops/{shopId}
        // Used to reject and remove a pending shop application from the Shops table in Admin.js.
        [HttpDelete("shops/{shopId:guid}")]
        public async Task<IActionResult> RejectShop(Guid shopId)
        {
            var shop = await _context.Shops.FirstOrDefaultAsync(s => s.ShopId == shopId);
            if (shop == null)
            {
                return NotFound(new { message = "Shop application not found." });
            }

            _context.Shops.Remove(shop);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{shop.ShopName} application rejected." });
        }

        // GET /api/Admin/users
        // Used to list all registered CIT-U accounts from the Users table for role management in Admin.js.
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.UserId,
                    u.Email,
                    Role = u.Role.ToString(),
                    u.IsEmailVerified
                })
                .OrderBy(u => u.Email)
                .ToListAsync();

            return Ok(users);
        }

        // PATCH /api/Admin/users/{userId}/role
        // Used to promote or change a user's Role in the Users table and send an Outlook notification email.
        [HttpPatch("users/{userId:guid}/role")]
        public async Task<IActionResult> UpdateUserRole(Guid userId, [FromBody] UpdateUserRoleRequest request)
        {
            if (!Enum.TryParse<UserRole>(request.Role?.Trim(), true, out var newRole))
            {
                return BadRequest(new { message = "Invalid role. Use Student, StoreOwner, or Admin." });
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            var oldRole = user.Role.ToString();
            if (user.Role == newRole)
            {
                return Ok(new
                {
                    message = $"{user.Email} is already {newRole}.",
                    userId = user.UserId,
                    email = user.Email,
                    role = user.Role.ToString(),
                    emailSent = false
                });
            }

            user.Role = newRole;
            await _context.SaveChangesAsync();

            bool emailSent = false;
            try
            {
                emailSent = await _emailService.SendRoleChangeEmailAsync(user.Email, oldRole, newRole.ToString());
            }
            catch
            {
                emailSent = false;
            }

            return Ok(new
            {
                message = emailSent
                    ? $"{user.Email} updated from {oldRole} to {newRole}. Outlook notification sent."
                    : $"{user.Email} updated from {oldRole} to {newRole}.",
                userId = user.UserId,
                email = user.Email,
                role = user.Role.ToString(),
                emailSent
            });
        }
    }
}
