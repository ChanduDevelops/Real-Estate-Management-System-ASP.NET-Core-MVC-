using CapstoneEONHousing.Data;
using CapstoneEONHousing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneEONHousing.Controllers
{
    public class StateController : Controller
    {
        private readonly EonHousingDbContext _context;

        public StateController(EonHousingDbContext context)
        {
            _context = context;
        }

        // GET: List all states
        public async Task<IActionResult> Index()
        {
            var states = await _context.States.ToListAsync();
            return View(states);
        }

        // GET: Add new state form
        public IActionResult Add()
        {
            return View();
        }

        // POST: Add a new state
        [HttpPost]
        public async Task<IActionResult> Add(State state)
        {
            if (ModelState.IsValid)
            {
                _context.States.Add(state);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(state);
        }

        // GET: Edit State
        public async Task<IActionResult> Edit(int id)
        {
            var state = await _context.States.FindAsync(id);
            if (state == null) return NotFound();

            return View(state);
        }

        // POST: Update State
        [HttpPost]
        public async Task<IActionResult> Edit(int id, State updatedState)
        {
            if (id != updatedState.StateId) return BadRequest();

            if (ModelState.IsValid)
            {
                _context.Update(updatedState);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(updatedState);
        }

        // DELETE: Remove a state
        public async Task<IActionResult> Delete(int id)
        {
            var state = await _context.States.FindAsync(id);
            if (state != null)
            {
                _context.States.Remove(state);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}