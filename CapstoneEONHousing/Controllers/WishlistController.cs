using CapstoneEONHousing.Data;
using CapstoneEONHousing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneEONHousing.Controllers
{
    [Authorize(Roles = "Buyer")]  // Only buyers can access this controller
    public class WishlistController : Controller
    {
        private readonly EonHousingDbContext _context;

        public WishlistController(EonHousingDbContext context)
        {
            _context = context;
        }

        // GET: View Wishlist
        public async Task<IActionResult> ViewWishlist()
        {
            var username = User.Identity.Name;
            var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserName == username);

            if (buyer == null)
            {
                return Unauthorized();
            }

            var wishlistItems = await _context.Wishlist
                .Where(w => w.BuyerId == buyer.BuyerId)
                .Include(w => w.Property)
                .ThenInclude(p => p.Seller)
                .ToListAsync();

            return View(wishlistItems);
        }

        // POST: Add Property to Wishlist
        [HttpPost]
        public async Task<IActionResult> AddToWishlist(int propertyId)
        {
            var username = User.Identity.Name;
            var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserName == username);

            if (buyer == null)
            {
                return RedirectToAction("Login", "Account");
                //return Unauthorized();
            }

            // Check if the property exists
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null)
            {
                TempData["ErrorMessage"] = "Property not found.";
                return RedirectToAction("ViewProperties", "Buyer");
            }
            // Check if the property is already in the wishlist
            var existingWishlistItem = await _context.Wishlist
                .FirstOrDefaultAsync(w => w.BuyerId == buyer.BuyerId && w.PropertyId == propertyId);

            if (existingWishlistItem != null)
            {
                TempData["ErrorMessage"] = "This property is already in your wishlist.";
                return RedirectToAction("ViewWishlist");
            }

            var wishlistItem = new Wishlist
            {
                BuyerId = buyer.BuyerId,
                PropertyId = propertyId
            };

            _context.Wishlist.Add(wishlistItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Property added to wishlist successfully.";
            return RedirectToAction("ViewWishlist");
        }

        // POST: Remove Property from Wishlist
        [HttpPost]
        public async Task<IActionResult> RemoveFromWishlist(int wishlistId)
        {
            var wishlistItem = await _context.Wishlist.FindAsync(wishlistId);

            if (wishlistItem == null)
            {
                TempData["ErrorMessage"] = "Wishlist item not found.";
                return RedirectToAction(nameof(ViewWishlist));
            }

            _context.Wishlist.Remove(wishlistItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Property removed from wishlist.";
            return RedirectToAction(nameof(ViewWishlist));
        }

        // POST: Move Property from Wishlist to Cart
        [HttpPost]
        public async Task<IActionResult> MoveToCart(int propertyId)
        {
            var username = User.Identity.Name;
            var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.EmailId == username);

            if (buyer == null)
            {
                return Unauthorized();
            }

            // Check if the property exists
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null)
            {
                TempData["ErrorMessage"] = "Property not found.";
                return RedirectToAction(nameof(ViewWishlist));
            }

            // Check if the property is already in the cart
            bool inCart = await _context.Carts
                .AnyAsync(c => c.BuyerId == buyer.BuyerId && c.PropertyId == propertyId);

            if (inCart)
            {
                TempData["ErrorMessage"] = "This property is already in your cart.";
                return RedirectToAction(nameof(ViewWishlist));
            }

            // Add to Cart
            var cartItem = new Cart
            {
                BuyerId = buyer.BuyerId,
                PropertyId = propertyId
            };

            _context.Carts.Add(cartItem);

            // Remove from Wishlist
            var wishlistItem = await _context.Wishlist
                .FirstOrDefaultAsync(w => w.BuyerId == buyer.BuyerId && w.PropertyId == propertyId);
            if (wishlistItem != null)
            {
                _context.Wishlist.Remove(wishlistItem);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Property moved to cart successfully.";
            return RedirectToAction(nameof(ViewWishlist));
        }
    }
}