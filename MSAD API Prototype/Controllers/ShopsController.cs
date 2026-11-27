using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MSAD_API_Prototype.Controllers
{
    public class ShopInventoryItemRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = "Apparel";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsRentable { get; set; } = false;
    }

    public class UpdateStockRequest
    {
        public int StockQuantity { get; set; }
    }

    // Controller for managing campus organization shops, their inventory, and their orders.
    [Route("api/[controller]")]
    [ApiController]
    public class ShopsController : ControllerBase
    {
        private readonly AppDBContext _context;

        public ShopsController(AppDBContext context)
        {
            _context = context;
        }

        // Used to list all campus org shops for public viewing and admin management.
        [HttpGet]
        public async Task<IActionResult> GetShops()
        {
            var shops = await _context.Shops
                .Include(s => s.Owner)
                .Select(s => new
                {
                    s.ShopId,
                    s.OwnerId,
                    OwnerEmail = s.Owner != null ? s.Owner.Email : string.Empty,
                    s.ShopName,
                    Status = s.Status.ToString(),
                    ItemCount = s.Inventory.Count
                })
                .ToListAsync();

            return Ok(shops);
        }

        // Used to fetch a single shop's profile and approval status for Shop.js and ShopOwner.js.
        [HttpGet("{shopId:guid}")]
        public async Task<IActionResult> GetShopById(Guid shopId)
        {
            var shop = await _context.Shops
                .Include(s => s.Owner)
                .Where(s => s.ShopId == shopId)
                .Select(s => new
                {
                    s.ShopId,
                    s.OwnerId,
                    OwnerEmail = s.Owner != null ? s.Owner.Email : string.Empty,
                    s.ShopName,
                    Status = s.Status.ToString()
                })
                .FirstOrDefaultAsync();

            if (shop == null)
            {
                return NotFound(new { message = "Shop not found." });
            }

            return Ok(shop);
        }

        // Used to retrieve all inventory listings belonging to a shop for Shop.js and ShopOwner.js.
        [HttpGet("{shopId:guid}/inventory")]
        public async Task<IActionResult> GetShopInventory(Guid shopId)
        {
            var inventory = await _context.Listings
                .Where(l => l.ShopId == shopId)
                .Select(l => new
                {
                    l.ListingId,
                    l.Title,
                    l.Category,
                    l.Price,
                    l.StockQuantity,
                    l.IsRentable
                })
                .ToListAsync();

            return Ok(inventory);
        }

        // Used to add a new product to a shop's inventory from ShopOwnerInventoryForm.js.
        [HttpPost("{shopId:guid}/inventory")]
        public async Task<IActionResult> AddShopInventoryItem(Guid shopId, [FromBody] ShopInventoryItemRequest request)
        {
            var shop = await _context.Shops.FirstOrDefaultAsync(s => s.ShopId == shopId);
            if (shop == null)
            {
                return NotFound(new { message = "Shop not found." });
            }

            if (string.IsNullOrWhiteSpace(request.Title) || request.Price < 0 || request.StockQuantity < 0)
            {
                return BadRequest(new { message = "Valid item title, price, and stock quantity are required." });
            }

            var listing = new Listing
            {
                ListingId = Guid.NewGuid(),
                SellerId = shop.OwnerId,
                ShopId = shop.ShopId,
                Title = request.Title.Trim(),
                Category = string.IsNullOrWhiteSpace(request.Category) ? "Apparel" : request.Category.Trim(),
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                IsRentable = request.IsRentable
            };

            _context.Listings.Add(listing);
            await _context.SaveChangesAsync();

            return Created($"/api/Listings/{listing.ListingId}", new
            {
                listing.ListingId,
                listing.Title,
                listing.Category,
                listing.Price,
                listing.StockQuantity,
                listing.IsRentable
            });
        }

        // Used to edit an existing shop product's details from ShopOwnerInventoryForm.js.
        [HttpPut("{shopId:guid}/inventory/{listingId:guid}")]
        public async Task<IActionResult> UpdateShopInventoryItem(Guid shopId, Guid listingId, [FromBody] ShopInventoryItemRequest request)
        {
            var listing = await _context.Listings
                .FirstOrDefaultAsync(l => l.ShopId == shopId && l.ListingId == listingId);

            if (listing == null)
            {
                return NotFound(new { message = "Inventory item not found for this shop." });
            }

            if (string.IsNullOrWhiteSpace(request.Title) || request.Price < 0 || request.StockQuantity < 0)
            {
                return BadRequest(new { message = "Valid item title, price, and stock quantity are required." });
            }

            listing.Title = request.Title.Trim();
            listing.Category = string.IsNullOrWhiteSpace(request.Category) ? listing.Category : request.Category.Trim();
            listing.Price = request.Price;
            listing.StockQuantity = request.StockQuantity;
            listing.IsRentable = request.IsRentable;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                listing.ListingId,
                listing.Title,
                listing.Category,
                listing.Price,
                listing.StockQuantity,
                listing.IsRentable
            });
        }

        // Used to save quick +/- stock stepper changes for an item in ShopOwner.js.
        [HttpPatch("{shopId:guid}/inventory/{listingId:guid}/stock")]
        public async Task<IActionResult> UpdateItemStock(Guid shopId, Guid listingId, [FromBody] UpdateStockRequest request)
        {
            if (request.StockQuantity < 0)
            {
                return BadRequest(new { message = "Stock quantity cannot be negative." });
            }

            var listing = await _context.Listings
                .FirstOrDefaultAsync(l => l.ShopId == shopId && l.ListingId == listingId);

            if (listing == null)
            {
                return NotFound(new { message = "Inventory item not found for this shop." });
            }

            listing.StockQuantity = request.StockQuantity;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                listing.ListingId,
                listing.StockQuantity
            });
        }

        // Used to list customer orders (Transactions) for a shop's items in ShopOwner.js.
        [HttpGet("{shopId:guid}/orders")]
        public async Task<IActionResult> GetShopOrders(Guid shopId)
        {
            var orders = await (
                from t in _context.Transactions
                join l in _context.Listings on t.ListingId equals l.ListingId
                join buyer in _context.Users on t.BuyerId equals buyer.UserId
                where l.ShopId == shopId
                select new
                {
                    t.TransactionId,
                    t.ListingId,
                    ItemTitle = l.Title,
                    Total = l.Price,
                    BuyerEmail = buyer.Email,
                    PaymentMethod = t.PaymentMethod ?? "GCash",
                    Status = t.Status.ToString()
                }
            ).ToListAsync();

            return Ok(orders);
        }

        // Used to mark a shop customer order as Completed from the Orders tab in ShopOwner.js.
        [HttpPatch("{shopId:guid}/orders/{transactionId:guid}/complete")]
        public async Task<IActionResult> CompleteShopOrder(Guid shopId, Guid transactionId)
        {
            var order = await (
                from t in _context.Transactions
                join l in _context.Listings on t.ListingId equals l.ListingId
                where t.TransactionId == transactionId && l.ShopId == shopId
                select t
            ).FirstOrDefaultAsync();

            if (order == null)
            {
                return NotFound(new { message = "Order not found for this shop." });
            }

            order.Status = TransactionState.Completed;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                order.TransactionId,
                Status = order.Status.ToString()
            });
        }
    }
}
