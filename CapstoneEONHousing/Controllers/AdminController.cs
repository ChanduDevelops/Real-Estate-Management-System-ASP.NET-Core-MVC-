using CapstoneEONHousing.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneEONHousing.Controllers
{
    [Authorize(Roles = "Admin")]  // Only Admins can access this controller
    public class AdminController : Controller
    {
        private readonly EonHousingDbContext _context;

        public AdminController(EonHousingDbContext context)
        {
            _context = context;
        }

        // GET: Admin Dashboard
        public async Task<IActionResult> Index()
        {
            ViewBag.States = await _context.States.ToListAsync(); // Load States for Dropdown
            ViewBag.Sellers = await _context.Sellers.ToListAsync(); // Load Sellers for Dropdown
            return View();
        }

        // GET: List all properties awaiting verification
        public async Task<IActionResult> PendingVerifications()
        {
            var pendingProperties = await _context.Properties
                .Where(p => !p.IsActive)  // Only show properties that are not yet verified
                .Include(p => p.Seller)   // Include Seller details
                .ToListAsync();

            return View(pendingProperties);
        }

        // POST: Approve/Verify Property
        [HttpPost]
        public async Task<IActionResult> VerifyProperty(int propertyId)
        {
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null)
            {
                return NotFound();
            }

            property.IsActive = true;  // Mark as Verified
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(PendingVerifications));
        }

        // GET: View all properties by Region
        public async Task<IActionResult> ViewPropertiesByRegion(int stateId)
        {
            var state = await _context.States.FindAsync(stateId);
            if (state == null)
            {
                return NotFound("State not found.");
            }

            var properties = await _context.Properties
                .Include(p => p.Seller)
                .Where(p => p.Seller.StateId == stateId)  // Filter by state
                .ToListAsync();

            ViewBag.StateName = state.StateName;
            return View(properties);
        }


        // GET: View properties added by a specific Owner
        public async Task<IActionResult> ViewPropertiesByOwner(int sellerId)
        {
            var seller = await _context.Sellers.FindAsync(sellerId);
            if (seller == null)
            {
                return NotFound("Seller not found.");
            }

            var properties = await _context.Properties
                .Include(p => p.Seller)
                .Where(p => p.SellerId == sellerId)
                .ToListAsync();

            ViewBag.SellerName = seller.UserName;
            return View(properties);
        }
        // POST: Deactivate Property with Reason
        [HttpPost]
        public async Task<IActionResult> DeactivateProperty(int propertyId, string reason)
        {
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null)
            {
                return NotFound();
            }

            property.IsActive = false;  // Mark as Deactivated
            property.DeactivationReason = reason;  // Save deactivation reason
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ManageProperties));
        }

        // POST: Activate Property (Re-enable deactivated property)
        [HttpPost]
        public async Task<IActionResult> ActivateProperty(int propertyId)
        {
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null)
            {
                return NotFound();
            }

            property.IsActive = true;  // Mark as Active
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ViewPropertiesByOwner), new { ownerId = property.SellerId });
        }

        // POST: Delete Property
        [HttpPost]
        public async Task<IActionResult> DeleteProperty(int propertyId)
        {
            var property = await _context.Properties.FindAsync(propertyId);
            if (property == null)
            {
                return NotFound();
            }

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ManageProperties));
        }

        // GET: Manage All Properties (Active & Inactive)
        public async Task<IActionResult> ManageProperties()
        {
            var properties = await _context.Properties.Include(p => p.Seller).ToListAsync();
            return View(properties);
        }
    }
}