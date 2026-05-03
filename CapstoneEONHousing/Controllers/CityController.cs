using CapstoneEONHousing.Data;
using CapstoneEONHousing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneEONHousing.Controllers
{
    public class CityController : Controller
    {
        private readonly EonHousingDbContext _context;

        public CityController(EonHousingDbContext context)
        {
            _context = context;
        }

        // GET: List all cities
        public async Task<IActionResult> Index()
        {
            var cities = await _context.Cities.Include(c => c.State).ToListAsync();
            return View(cities);
        }

        // GET: Add new city form
        public async Task<IActionResult> Add()
        {
            ViewBag.States = await _context.States.ToListAsync();  // Ensure states are loaded
            return View();
        }

        // POST: Add a new city
        [HttpPost]
        public async Task<IActionResult> Add(City city)
        {


            // Ensure state exists before adding city
            var state = await _context.States.FindAsync(city.StateId);
            if (ModelState.IsValid)
            {
                _context.Cities.Add(city);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.States = await _context.States.ToListAsync();  // Reload states if validation fails
            return View(city);



        }

        // GET: Edit City
        public async Task<IActionResult> Edit(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city == null) return NotFound();

            ViewBag.States = await _context.States.ToListAsync();
            return View(city);
        }

        // POST: Update City
        [HttpPost]
        public async Task<IActionResult> Edit(int id, City updatedCity)
        {
            if (id != updatedCity.CityId) return BadRequest();

            if (ModelState.IsValid)
            {
                _context.Update(updatedCity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.States = await _context.States.ToListAsync();
            return View(updatedCity);
        }

        // DELETE: Remove a city
        public async Task<IActionResult> Delete(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city != null)
            {
                _context.Cities.Remove(city);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}