using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MSAD_API_Prototype.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListingsController : ControllerBase
    {
        private readonly AppDBContext _context;

        public ListingsController(AppDBContext context)
        {
            _context = context;
        }

        [HttpGet] // GET: api/Listings
        public async Task<IActionResult> GetListings([FromQuery] bool includeOutOfStock = false)
        {
            var query = _context.Listings
                .Include(l => l.Seller)
                .Include(l => l.Shop)
                .AsQueryable();

            if (!includeOutOfStock)
            {
                query = query.Where(l => l.StockQuantity > 0);
            }

            var listings = await query
                .Select(l => new
                {
                    l.ListingId,
                    l.SellerId,
                    SellerEmail = l.Seller != null ? l.Seller.Email : string.Empty,
                    l.ShopId,
                    ShopName = l.Shop != null ? l.Shop.ShopName : null,
                    l.Title,
                    l.Category,
                    l.Price,
                    l.IsRentable,
                    l.StockQuantity
                })
                .ToListAsync();

            return Ok(listings);
        }

        [HttpGet("{id:guid}")] // GET: api/Listings/{id}
        public async Task<IActionResult> GetListingById(Guid id)
        {
            var listing = await _context.Listings
                .Include(l => l.Seller)
                .Include(l => l.Shop)
                .Where(l => l.ListingId == id)
                .Select(l => new
                {
                    l.ListingId,
                    l.SellerId,
                    SellerEmail = l.Seller != null ? l.Seller.Email : string.Empty,
                    l.ShopId,
                    ShopName = l.Shop != null ? l.Shop.ShopName : null,
                    l.Title,
                    l.Category,
                    l.Price,
                    l.IsRentable,
                    l.StockQuantity
                })
                .FirstOrDefaultAsync();

            if (listing == null)
            {
                return NotFound(new { message = "Listing not found." });
            }

            return Ok(listing);
        }

        [HttpPost] // POST: api/Listings
        public async Task<IActionResult> CreateListing(Listing listing)
        {
            if (listing.ListingId == Guid.Empty)
            {
                listing.ListingId = Guid.NewGuid();
            }

            _context.Listings.Add(listing);
            await _context.SaveChangesAsync();

            return Created($"/api/Listings/{listing.ListingId}", listing);
        }
    }
}
