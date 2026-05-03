using CapstoneEONHousing.Data;
using CapstoneEONHousing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneEONHousing.Controllers
{
    [Authorize(Roles = "Buyer")]  // Only buyers can access this controller
    public class BuyerController : Controller
    {
        private readonly EonHousingDbContext _context;

        public BuyerController(EonHousingDbContext context)
        {
            _context = context;
        }

        // GET: Buyer Dashboard
        public IActionResult Index()
        {
            return View();
        }

        // GET: View Available Properties
        public async Task<IActionResult> ViewProperties(string searchRegion, string propertyType, string sortOrder)
        {
            var properties = _context.Properties
                .Where(p => p.IsActive)  // Show only verified properties
                                         // .Include(p => p.Seller)
                .AsQueryable();

            // Search by Region
            if (!string.IsNullOrEmpty(searchRegion))
            {
                properties = properties.Where(p => p.Address.Contains(searchRegion));
            }

            // Filter by Property Type
            if (!string.IsNullOrEmpty(propertyType))
            {
                properties = properties.Where(p => p.PropertyType == propertyType);
            }

            // Fix: Convert to List Before Sorting (Avoids IQueryable Conflict)
            var propertyList = await properties.ToListAsync();

            // Apply Sorting on In-Memory List (LINQ to Objects)
            propertyList = sortOrder switch
            {
                "low-to-high" => propertyList.OrderBy(p => (double)p.PriceRange).ToList(),
                "high-to-low" => propertyList.OrderByDescending(p => (double)p.PriceRange).ToList(),
                _ => propertyList.OrderBy(p => p.PropertyName).ToList()
            };

            return View(propertyList);
        }

        // GET: View Property Details
        public async Task<IActionResult> ViewPropertyDetails(int propertyId)
        {
            var property = await _context.Properties
                .Include(p => p.Seller)
                .FirstOrDefaultAsync(p => p.PropertyId == propertyId);

            if (property == null)
            {
                return NotFound();
            }

            return View(property);
        }

        // POST: Add Property to Cart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int propertyId)
        {
            var username = User.Identity.Name;
            var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserName == username);

            if (buyer == null)
            {
                return Unauthorized();
            }

            // Check if the property is already in the cart
            var existingCartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.BuyerId == buyer.BuyerId && c.PropertyId == propertyId);

            if (existingCartItem != null)
            {
                TempData["ErrorMessage"] = "This property is already in your cart.";
                return RedirectToAction(nameof(ViewCart));
            }

            var cartItem = new Cart
            {
                BuyerId = buyer.BuyerId,
                PropertyId = propertyId
            };

            _context.Carts.Add(cartItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Property added to cart successfully.";
            return RedirectToAction(nameof(ViewCart));
        }

        // GET: View Cart
        public async Task<IActionResult> ViewCart()
        {
            var username = User.Identity.Name;
            var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserName == username);

            if (buyer == null)
            {
                return Unauthorized();
            }

            var cartItems = await _context.Carts
                .Where(c => c.BuyerId == buyer.BuyerId)
                .Include(c => c.Property)
                .ThenInclude(p => p.Seller)
                .ToListAsync();

            return View(cartItems);
        }

        // POST: Remove Property from Cart
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartId)
        {
            var cartItem = await _context.Carts.FindAsync(cartId);

            if (cartItem == null)
            {
                return NotFound();
            }

            _context.Carts.Remove(cartItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Property removed from cart.";
            return RedirectToAction(nameof(ViewCart));
        }
    }
}