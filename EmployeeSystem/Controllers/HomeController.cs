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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                // Find the employee by EmployyeId
                var employee = await _context.MasterEmployee.FirstOrDefaultAsync(e => e.EmployeeId == id);

                if (employee == null)
                {
                    TempData["ErrorMessage"] = "Employee not found.";
                    return RedirectToAction("GetEmployeeDeatils");
                }

                //Finding related login record

                var userLogin = await _context.UserLogin.FirstOrDefaultAsync(u => u.EmployeeId == id);
                if (userLogin == null)
                { 
                   _context.UserLogin.Remove(userLogin);
                }

                _context.MasterEmployee.Remove(employee);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Employee deleted successfully.";

                return RedirectToAction("Privacy", "Home");

            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the employee.";
            }

            return RedirectToAction("Privacy", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> EditEmployee(int id)
        {
            try
            {
                var employee = await _context.MasterEmployee
                    .FirstOrDefaultAsync(e => e.EmployeeId == id && !e.IsDeleted);

                if(employee == null)
                {
                    TempData["ErrorMessage"] = "Employee not found.";

                    return RedirectToAction("GetEmployeeDetails");
                }

                return View(employee);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while fetching employee details.";
                return RedirectToAction("GetEmployeeDeatils");
            }
        }


        [HttpPost]
        public async Task<IActionResult> EditEmployee(MasterEmployee masterEmployee, string password)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(masterEmployee);
                }

                // 1. Find existing employee
                var emp = await _context.MasterEmployee
                    .FirstOrDefaultAsync(e =>
                        e.EmployeeId == masterEmployee.EmployeeId &&
                        !e.IsDeleted);

                if (emp == null)
                {
                    TempData["ErrorMessage"] = "Employee not found.";
                    return RedirectToAction("Privacy", "Home");
                }

                // 2. Validate password
                if (!string.IsNullOrWhiteSpace(password) && password.Length < 8)
                {
                    ModelState.AddModelError("Password",
                        "Password must contain at least 8 characters.");

                    return View(masterEmployee);
                }

                // 3. Trim email
                masterEmployee.Email = masterEmployee.Email.Trim();

                // 4. Check duplicate email
                bool isEmailExists = await _context.MasterEmployee
                    .AnyAsync(e => e.Email == masterEmployee.Email
                                && e.EmployeeId != masterEmployee.EmployeeId);

                if (isEmailExists)
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    return View(masterEmployee);
                }

                // 5. Check duplicate employee code
                bool isEmployeeCodeExists = await _context.MasterEmployee
                    .AnyAsync(e => e.EmployeeCode == masterEmployee.EmployeeCode
                                && e.EmployeeId != masterEmployee.EmployeeId);

                if (isEmployeeCodeExists)
                {
                    ModelState.AddModelError("EmployeeCode", "Employee code already exists.");
                    return View(masterEmployee);
                }

                // 6. Update MasterEmployee table
                emp.EmployeeCode = masterEmployee.EmployeeCode;
                emp.FullName = masterEmployee.FullName;
                emp.Gender = masterEmployee.Gender;
                emp.DateOfBirth = masterEmployee.DateOfBirth;
                emp.BloodGroup = masterEmployee.BloodGroup;
                emp.MaritalStatus = masterEmployee.MaritalStatus;
                emp.Email = masterEmployee.Email;
                emp.MobileNumber = masterEmployee.MobileNumber;
                emp.Address = masterEmployee.Address;
                emp.Department = masterEmployee.Department;
                emp.Designation = masterEmployee.Designation;
                emp.JoiningDate = masterEmployee.JoiningDate;
                emp.EmploymentType = masterEmployee.EmploymentType;
                emp.ReportingManager = masterEmployee.ReportingManager;
                emp.Salary = masterEmployee.Salary;
                emp.EmployeeStatus = masterEmployee.EmployeeStatus;

                emp.UpdatedDate = DateTime.UtcNow;

                // 7. Find existing login record
                var userLogin = await _context.UserLogin
                    .FirstOrDefaultAsync(u => u.EmployeeId == emp.EmployeeId);

                if (userLogin != null)
                {
                    userLogin.Email = emp.Email;
                    userLogin.UpdatedDate = DateTime.UtcNow;

                    // Update password only if entered
                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        userLogin.Password = password;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(password))
                {
                    var newUserLogin = new UserLogin
                    {
                        EmployeeId = emp.EmployeeId,
                        Email = emp.Email,
                        Password = password,
                        CreatedDate = DateTime.UtcNow,
                        UpdatedDate = DateTime.UtcNow
                    };

                    _context.UserLogin.Add(newUserLogin);
                }

                // 8. Save both table changes
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Employee details updated successfully!";

                return RedirectToAction("Privacy", "Home");
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while updating employee details.";

                return RedirectToAction("Privacy", "Home");
            }
        }


    }
}
