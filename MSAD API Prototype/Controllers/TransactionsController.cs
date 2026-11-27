using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MSAD_API_Prototype.Controllers
{
    public class BuyRequest
    {
        public Guid ListingId { get; set; }
        public Guid BuyerId { get; set; }
        public string PaymentMethod { get; set; } = "GCash";
    }

    public class RentRequest
    {
        public Guid ListingId { get; set; }
        public Guid BuyerId { get; set; }
        public int Days { get; set; } = 1;
        public decimal DepositAmount { get; set; } = 200m;
        public string PaymentMethod { get; set; } = "GCash";
    }

    public class UpdateRentalStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }

    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDBContext _context;

        public TransactionsController(AppDBContext context)
        {
            _context = context;
        }

        [HttpPost("buy")]
        public async Task<IActionResult> Buy([FromBody] BuyRequest request)
        {
            if (request.ListingId == Guid.Empty || request.BuyerId == Guid.Empty)
            {
                return BadRequest(new { message = "ListingId and BuyerId are required." });
            }

            var listing = await _context.Listings.FirstOrDefaultAsync(l => l.ListingId == request.ListingId);
            if (listing == null)
            {
                return NotFound(new { message = "Listing not found." });
            }

            if (listing.StockQuantity <= 0)
            {
                return BadRequest(new { message = "This item is out of stock." });
            }

            var transaction = new Transaction
            {
                TransactionId = Guid.NewGuid(),
                ListingId = listing.ListingId,
                BuyerId = request.BuyerId,
                SellerId = listing.SellerId,
                PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "GCash" : request.PaymentMethod.Trim(),
                Status = TransactionState.Paid
            };

            listing.StockQuantity -= 1;

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Purchase recorded!",
                transactionId = transaction.TransactionId,
                listingId = listing.ListingId,
                remainingStock = listing.StockQuantity,
                paymentMethod = transaction.PaymentMethod,
                status = transaction.Status.ToString()
            });
        }

        [HttpPost("rent")]
        public async Task<IActionResult> Rent([FromBody] RentRequest request)
        {
            if (request.ListingId == Guid.Empty || request.BuyerId == Guid.Empty)
            {
                return BadRequest(new { message = "ListingId and BuyerId are required." });
            }

            if (request.Days < 1 || request.Days > 30)
            {
                return BadRequest(new { message = "Rental duration must be between 1 and 30 days." });
            }

            var listing = await _context.Listings.FirstOrDefaultAsync(l => l.ListingId == request.ListingId);
            if (listing == null)
            {
                return NotFound(new { message = "Listing not found." });
            }

            if (!listing.IsRentable)
            {
                return BadRequest(new { message = "This item is for sale only, not for rent." });
            }

            if (listing.StockQuantity <= 0)
            {
                return BadRequest(new { message = "This item is currently out of stock." });
            }

            var now = DateTime.UtcNow;
            var transaction = new Transaction
            {
                TransactionId = Guid.NewGuid(),
                ListingId = listing.ListingId,
                BuyerId = request.BuyerId,
                SellerId = listing.SellerId,
                PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "GCash" : request.PaymentMethod.Trim(),
                Status = TransactionState.Pending
            };

            var rental = new Rental
            {
                RentalId = Guid.NewGuid(),
                TransactionId = transaction.TransactionId,
                StartDate = now,
                DueDate = now.AddDays(request.Days),
                Status = RentalState.Requested,
                DepositAmount = request.DepositAmount > 0 ? request.DepositAmount : 200m
            };

            listing.StockQuantity -= 1;

            _context.Transactions.Add(transaction);
            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Rental request sent!",
                transactionId = transaction.TransactionId,
                rentalId = rental.RentalId,
                listingId = listing.ListingId,
                remainingStock = listing.StockQuantity,
                startDate = rental.StartDate,
                dueDate = rental.DueDate,
                depositAmount = rental.DepositAmount,
                status = rental.Status.ToString()
            });
        }

        [HttpGet("rentals")]
        public async Task<IActionResult> GetRentals([FromQuery] Guid? userId)
        {
            var query = from r in _context.Rentals
                        join t in _context.Transactions on r.TransactionId equals t.TransactionId
                        join l in _context.Listings on t.ListingId equals l.ListingId
                        join buyer in _context.Users on t.BuyerId equals buyer.UserId
                        join seller in _context.Users on t.SellerId equals seller.UserId
                        select new
                        {
                            r.RentalId,
                            r.TransactionId,
                            r.StartDate,
                            r.DueDate,
                            Status = r.Status.ToString(),
                            r.DepositAmount,
                            t.BuyerId,
                            BuyerEmail = buyer.Email,
                            t.SellerId,
                            SellerEmail = seller.Email,
                            t.ListingId,
                            ListingTitle = l.Title,
                            l.Price
                        };

            if (userId.HasValue && userId.Value != Guid.Empty)
            {
                query = query.Where(x => x.BuyerId == userId.Value || x.SellerId == userId.Value);
            }

            var rentals = await query.OrderByDescending(x => x.StartDate).ToListAsync();
            return Ok(rentals);
        }

        [HttpPatch("rentals/{rentalId:guid}/status")]
        public async Task<IActionResult> UpdateRentalStatus(Guid rentalId, [FromBody] UpdateRentalStatusRequest request)
        {
            if (!Enum.TryParse<RentalState>(request.Status?.Trim(), true, out var nextStatus))
            {
                return BadRequest(new { message = "Invalid rental status. Use Requested, Approved, Active, Returned, or Completed." });
            }

            var rental = await _context.Rentals
                .Include(r => r.Transaction)
                .FirstOrDefaultAsync(r => r.RentalId == rentalId);

            if (rental == null)
            {
                return NotFound(new { message = "Rental not found." });
            }

            var isValidTransition = (rental.Status, nextStatus) switch
            {
                (RentalState.Requested, RentalState.Approved) => true,
                (RentalState.Approved, RentalState.Active) => true,
                (RentalState.Active, RentalState.Returned) => true,
                (RentalState.Returned, RentalState.Completed) => true,
                _ => false
            };

            if (!isValidTransition)
            {
                return BadRequest(new
                {
                    message = $"Cannot move rental from {rental.Status} directly to {nextStatus}."
                });
            }

            var previousStatus = rental.Status;
            rental.Status = nextStatus;

            int? updatedStock = null;
            if (previousStatus == RentalState.Active && nextStatus == RentalState.Returned && rental.Transaction != null)
            {
                var listing = await _context.Listings.FirstOrDefaultAsync(l => l.ListingId == rental.Transaction.ListingId);
                if (listing != null)
                {
                    listing.StockQuantity += 1;
                    updatedStock = listing.StockQuantity;
                }
            }

            if (nextStatus == RentalState.Completed && rental.Transaction != null)
            {
                rental.Transaction.Status = TransactionState.Completed;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Rental updated to {rental.Status}.",
                rentalId = rental.RentalId,
                status = rental.Status.ToString(),
                updatedStock
            });
        }
    }
}
