using EmployeeSystem.Data;
using EmployeeSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EmployeeSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Privacy()
        {
            try
            {
                var employeeDetails = await _context.MasterEmployee
                    .Where(e => !e.IsDeleted)
                    .OrderByDescending(e => e.EmployeeId)
                    .ToListAsync();

                return View(employeeDetails);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while fetching employee details.";
                return View();

            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MasterEmployee masterEmployee, string password)
        {
            try
            {
                // Password validation
                if (string.IsNullOrWhiteSpace(password))
                {
                    ModelState.AddModelError("password", "Password is required.");
                }
                else if (password.Length < 8)
                {
                    ModelState.AddModelError("password", "Password must contain at least 8 characters.");
                }

                // Model validation
                if (!ModelState.IsValid)
                {
                    return View("Index", masterEmployee);
                }

                masterEmployee.Email = masterEmployee.Email.Trim();

                // Check duplicate email
                bool isEmailExists = await _context.MasterEmployee
                    .AnyAsync(e => e.Email == masterEmployee.Email);

                if (isEmailExists)
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    return View("Index", masterEmployee);
                }

                // Check duplicate employee code
                bool isEmployeeCodeExists = await _context.MasterEmployee
                    .AnyAsync(e => e.EmployeeCode == masterEmployee.EmployeeCode);

                if (isEmployeeCodeExists)
                {
                    ModelState.AddModelError("EmployeeCode", "Employee code already exists.");
                    return View("Index", masterEmployee);
                }

                // Save employee details
                masterEmployee.CreatedDate = DateTime.UtcNow;
                masterEmployee.IsDeleted = false;

                _context.MasterEmployee.Add(masterEmployee);
                await _context.SaveChangesAsync();

                // Save login details
                var userLogin = new UserLogin
                {
                    EmployeeId = masterEmployee.EmployeeId,
                    Email = masterEmployee.Email,
                    Password = password,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                _context.UserLogin.Add(userLogin);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Employee created successfully!";

                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while creating the employee.";
                return View("Index", masterEmployee);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeDeatils()
        {
            try
            {
                var employeeDetails = await _context.MasterEmployee
                    .Where(e => !e.IsDeleted)
                    .OrderByDescending(e => e.EmployeeId)
                    .ToListAsync();

                return View(employeeDetails);
            }
            catch(Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while fetching employee details.";
                return View();

            }
            
        }
    }
}
