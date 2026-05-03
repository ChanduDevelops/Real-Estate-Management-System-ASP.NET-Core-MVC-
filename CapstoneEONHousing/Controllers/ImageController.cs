using CapstoneEONHousing.Data;
using CapstoneEONHousing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneEONHousing.Controllers
{
    [Authorize(Roles = "Seller")]  // Only Sellers can upload images
    public class ImageController : Controller
    {
        private readonly EonHousingDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ImageController(EonHousingDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: View Images of a Specific Property
        public async Task<IActionResult> ViewImages(int propertyId)
        {
            var property = await _context.Properties.Include(p => p.Seller).FirstOrDefaultAsync(p => p.PropertyId == propertyId);
            if (property == null)
            {
                return NotFound("Property not found.");
            }

            var images = await _context.Images.Where(i => i.PropertyId == propertyId).ToListAsync();
            ViewBag.Property = property;
            return View(images);
        }

        // GET: Upload Image Page
        public IActionResult UploadImage(int propertyId)
        {
            ViewBag.PropertyId = propertyId;
            return View();
        }

        // POST: Upload Image
        [HttpPost]
        public async Task<IActionResult> UploadImage(int propertyId, IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("", "Please select an image.");
                ViewBag.PropertyId = propertyId;
                return View();
            }

            // Save Image to wwwroot/images
            var fileName = Path.GetFileName(imageFile.FileName);
            var filePath = Path.Combine(_environment.WebRootPath, "images", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // Save Image Path in Database
            var image = new Image
            {
                PropertyId = propertyId,
                ImagePath = "/images/" + fileName
            };

            _context.Images.Add(image);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ViewImages), new { propertyId });
        }

        // POST: Delete Image
        [HttpPost]
        public async Task<IActionResult> DeleteImage(int imageId, int propertyId)
        {
            var image = await _context.Images.FindAsync(imageId);
            if (image == null)
            {
                return NotFound();
            }

            // Delete the physical file
            var filePath = Path.Combine(_environment.WebRootPath, image.ImagePath.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _context.Images.Remove(image);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ViewImages), new { propertyId });
        }
    }
}