using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MSAD_API_Prototype.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopsController : ControllerBase
    {
        private readonly AppDBContext _context;
        //context represents a single session with the databse 
        public ShopsController(AppDBContext context)
        {

            _context = context;

        }


        [HttpGet("{shopId}/inventory")]
        public async Task<IActionResult> GetShopInventory(Guid ShopId)
        {//retrieves the inventory from 
            var inventory = await _context.Listings.Where(l=>l.ShopId == ShopId).Select(l=> new

            {
                l.ListingId,
                l.Title,
                l.Category,
                l.Price,
                l.StockQuantity,

            }).ToListAsync();
            
            if (!inventory.Any())
            {
                return NotFound(new { Message = "No inventory for this shop."});
            }

            return Ok(inventory);

        }


    }
}
