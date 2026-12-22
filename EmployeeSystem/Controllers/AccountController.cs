
using EmployeeSystem.Data;
using EmployeeSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace EmployeeSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check user credentials in database
            var user = await _context.UserLogin
                .FirstOrDefaultAsync(u =>
                    u.Email == model.Email &&
                    u.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password.");

                return View(model);
            }

            // Create user claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Email)
            };

            // Create identity
            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Create authentication cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // Redirect after successful login
            return RedirectToAction("Index", "Home");
        }

        // Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Account");
        }
    }
}

/*
 * 
 Create database EmployeeSystem

use EmployeeSystem

select * from MasterEmployee

CREATE TABLE MasterEmployee
(
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,

    EmployeeCode NVARCHAR(20) NOT NULL UNIQUE,

    FullName NVARCHAR(100) NOT NULL,

    Gender NVARCHAR(10) NULL,

    DateOfBirth DATE NULL,

    BloodGroup NVARCHAR(5) NULL,

    MaritalStatus NVARCHAR(20) NULL,

    Email NVARCHAR(100) NOT NULL UNIQUE,

    MobileNumber NVARCHAR(15) NOT NULL,

    Address NVARCHAR(250) NULL,

    Department NVARCHAR(100) NOT NULL,

    Designation NVARCHAR(100) NOT NULL,

    JoiningDate DATE NOT NULL,

    EmploymentType NVARCHAR(50) NULL,

    ReportingManager NVARCHAR(100) NULL,

    Salary DECIMAL(18,2) NOT NULL,

    EmployeeStatus NVARCHAR(20) NOT NULL DEFAULT 'Active',

    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),

    UpdatedDate DATETIME2 NULL,

    IsDeleted BIT NOT NULL DEFAULT 0
);


select * from UserLogin

drop table UserLogin

CREATE TABLE UserLogin
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,

    EmployeeId INT NOT NULL UNIQUE,

    Email NVARCHAR(100) NOT NULL UNIQUE,

    Password NVARCHAR(500) NOT NULL,

    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),

    UpdatedDate DATETIME2 NULL,

    CONSTRAINT FK_UserLogin_MasterEmployee
        FOREIGN KEY (EmployeeId)
        REFERENCES MasterEmployee(EmployeeId)
);
*/