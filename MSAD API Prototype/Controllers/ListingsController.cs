using Microsoft.AspNetCore.Http;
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


        [HttpGet] //Get: api/Listings
        public async Task<IActionResult> GetListings()
        {
            //listing says this table specifically and .ToListAsync triggers the qury 
            var listings = await _context.Listings.ToListAsync();
            return Ok(listings); // Returns 200 OK with the data
        }

        
        [HttpPost] //Post: api/Listings
        public async Task<IActionResult> CreateListing(Listing listing)
        {
            
            _context.Listings.Add(listing);
            // save tp SQL database
            await _context.SaveChangesAsync();

            // Returns 201 Created status
            return Created($"/api/Listings/{listing.ListingId}", listing);
        }

    }


}
