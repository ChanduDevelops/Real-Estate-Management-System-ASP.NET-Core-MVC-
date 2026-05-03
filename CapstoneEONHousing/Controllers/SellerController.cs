using CapstoneEONHousing.Data;
using CapstoneEONHousing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneEONHousing.Controllers
{
    [Authorize(Roles = "Seller")]  // Only sellers can access this controller
    public class SellerController : Controller
    {
        private readonly EonHousingDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public SellerController(EonHousingDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET: Add Property Page
        public IActionResult AddProperty()
        {
            return View();
        }

        // POST: Add Property
        [HttpPost]
        public async Task<IActionResult> AddProperty(Property property)
        {
            if (ModelState.IsValid)
            {
                // Get the currently logged-in seller's username
                var username = User.Identity.Name;
                var seller = await _context.Sellers.FirstOrDefaultAsync(s => s.UserName == username);

                if (seller == null)
                {
                    ModelState.AddModelError("", "Seller not found.");
                    return View(property);
                }

                // Assign the SellerId before saving
                property.SellerId = seller.SellerId;
                property.IsActive = false;  // Initially set as inactive, Admin will verify
                _context.Properties.Add(property);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ViewNotVerifiedProperties));
            }
            return View(property);
        }

        // GET: Edit Property Page
        public async Task<IActionResult> EditProperty(int id)
        {
            var property = await _context.Properties.FindAsync(id);

            if (property == null)
            {
                return NotFound();
            }
            return View(property);
        }

        // POST: Edit Property
        [HttpPost]
        public async Task<IActionResult> EditProperty(int id, Property updatedProperty)
        {
            if (id != updatedProperty.PropertyId)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                // Log or inspect the validation errors
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return View(updatedProperty);
            }


            if (ModelState.IsValid)
            {
                var existingProduct = await _context.Properties.FindAsync(id);
                existingProduct.PropertyName = updatedProperty.PropertyName;
                existingProduct.PropertyType = updatedProperty.PropertyType;
                existingProduct.PropertyOption = updatedProperty.PropertyOption;
                existingProduct.Description = updatedProperty.Description;
                existingProduct.Address = updatedProperty.Address;
                // existingProduct.State=updatedProperty.State;
                existingProduct.PriceRange = updatedProperty.PriceRange;
                existingProduct.InitialDeposit = updatedProperty.InitialDeposit;
                existingProduct.Landmark = updatedProperty.Landmark;


                // _context.Update(updatedProperty);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(ViewVerifiedProperties));
            }
            return View(updatedProperty);
        }

        // GET: View All Verified Properties
        public async Task<IActionResult> ViewVerifiedProperties()
        {
            var username = User.Identity.Name;
            var seller = await _context.Sellers.FirstOrDefaultAsync(s => s.UserName == username);

            if (seller == null) return NotFound();

            var properties = await _context.Properties
                .Where(p => p.IsActive && p.SellerId == seller.SellerId)  // Show only verified properties of this seller
                .ToListAsync();

            return View(properties);
        }

        // GET: View All Deactivated Properties
        public async Task<IActionResult> ViewDeactivatedProperties()
        {
            var username = User.Identity.Name;
            var seller = await _context.Sellers.FirstOrDefaultAsync(s => s.UserName == username);

            if (seller == null) return NotFound();

            var properties = await _context.Properties
                .Where(p => !p.IsActive && p.SellerId == seller.SellerId)  // Show only deactivated properties of this seller
                .ToListAsync();

            return View(properties);
        }
        // GET: View All Not Verified Properties
        public async Task<IActionResult> ViewNotVerifiedProperties()
        {
            var username = User.Identity.Name;
            var seller = await _context.Sellers.FirstOrDefaultAsync(s => s.UserName == username);

            if (seller == null) return NotFound();

            var properties = await _context.Properties
                .Where(p => !p.IsActive && p.SellerId == seller.SellerId)  // Show only NOT verified properties
                .ToListAsync();

            return View(properties);
        }

        // POST: Upload Image for Property
        [HttpPost]
        public async Task<IActionResult> UploadImage(int propertyId, IFormFile imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var filePath = Path.Combine(_environment.WebRootPath, "images", imageFile.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                var image = new Image
                {
                    PropertyId = propertyId,
                    ImagePath = "/images/" + imageFile.FileName
                };

                _context.Images.Add(image);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(ViewVerifiedProperties));
        }
    }
}
