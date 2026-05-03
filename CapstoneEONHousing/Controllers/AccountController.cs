using System.Linq;
using System.Security.Claims;
using CapstoneEONHousing.Data;
using CapstoneEONHousing.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CapstoneEONHousing.Controllers
{
    public class AccountController : Controller
    {
        private readonly EonHousingDbContext _context;

        public AccountController(EonHousingDbContext context)
        {
            _context = context;
        }

        // GET: Registration Page
        public IActionResult Register()
        {
            
            //check if user is aleray logged in
            if (HttpContext.User.Identity.IsAuthenticated)

            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                else if (User.IsInRole("Buyer")) 
                {
                    RedirectToAction("Index", "Buyer");
                }
                else
                {
                    RedirectToAction("Index", "Seller");
                }
                
            }

            return View();
        }

        // POST: Register New User
        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == user.UserName);
                if (existingUser != null)
                {
                    ModelState.AddModelError("DuplicateUser", "Username already exists.");
                    return View(user);
                }

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Redirect to Seller Registration if user selects Seller role
                if (user.UserType == "Seller")
                {
                    return RedirectToAction("RegisterSeller", new { userName = user.UserName });
                }
                if (user.UserType == "Buyer")
                {
                    return RedirectToAction("RegisterBuyer", new { userName = user.UserName });
                }

                return RedirectToAction("Login");
            }
            return View(user);
        }

        // GET: Seller Registration Page (Manual)
        public async Task<IActionResult> RegisterSeller(string userName)
        {
            ViewBag.States = await _context.States.ToListAsync();


            if (string.IsNullOrEmpty(userName))
            {
                ModelState.AddModelError("", "Username is required.");
                return RedirectToAction("Register");
            }

            var seller = new Seller { UserName = userName };
            return View(seller);
        }


        [HttpGet]
        public async Task<IActionResult> GetCitiesByState(int stateId)
        {
            if (stateId <= 0)
            {
                return BadRequest("Invalid state ID.");
            }

            var cities = await _context.Cities
                .Where(c => c.StateId == stateId)
                .Select(c => new { c.CityId, c.CityName }) // Returns only necessary data
                .ToListAsync();

            return Json(cities);
        }


        // POST: Register Seller (Manual)
        [HttpPost]
        public async Task<IActionResult> RegisterSeller(Seller seller)
        {
            if (string.IsNullOrEmpty(seller.UserName))
            {
                ModelState.AddModelError("", "Username is required.");
                return View(seller);
            }
            ViewBag.States = await _context.States.ToListAsync();
            if (ModelState.IsValid)
            {
                _context.Sellers.Add(seller);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            if (!ModelState.IsValid)
            {
                if (!ModelState.IsValid)
                {
                    // Log or inspect the validation errors
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine(error.ErrorMessage);
                    }
                    return View(seller);
                }
            }
            return View(seller);
        }

        // GET: Seller Registration Page (Manual)
        public IActionResult RegisterBuyer(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                ModelState.AddModelError("", "Username is required.");
                return RedirectToAction("Register");
            }

            var buyer = new Buyer { UserName = userName };
            return View(buyer);
        }

        // POST: Register Seller (Manual)
        [HttpPost]
        public async Task<IActionResult> RegisterBuyer(Buyer buyer)
        {
            if (string.IsNullOrEmpty(buyer.UserName))
            {
                ModelState.AddModelError("", "Username is required.");
                return View(buyer);
            }
            if (ModelState.IsValid)
            {
                _context.Buyers.Add(buyer);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            if (!ModelState.IsValid)
            {
                if (!ModelState.IsValid)
                {
                    // Log or inspect the validation errors
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine(error.ErrorMessage);
                    }
                    return View(buyer);
                }
            }
            return View(buyer);
        }
        // GET: Login Page
        public IActionResult Login()
        {
            //check if user is aleray logged in
            if (HttpContext.User.Identity.IsAuthenticated)

            {
                var role = HttpContext.User.Claims.FirstOrDefault(C => C.Type == ClaimTypes.Role).Value;

                if (role=="Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else if (role == "Buyer")
                {
                    RedirectToAction("Index", "Buyer");
                }
                else
                {
                    RedirectToAction("Index", "Seller");
                }

            }
           

            return View();
        
        
        }

        // POST: Login Authentication
        [HttpPost]
        public async Task<IActionResult> Login(string userName, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password);

            if (user == null)
            {
                ModelState.AddModelError("error", "Invalid username or password.");
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.UserType)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return user.UserType switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Seller" => RedirectToAction("Index", "Seller"),
                "Buyer" => RedirectToAction("Index", "Buyer"),
                _ => RedirectToAction("Login")
            };
        }

        // GET: Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}