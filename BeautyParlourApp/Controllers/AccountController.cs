using BeautyParlourApp.DAL;
using BeautyParlourApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BeautyParlourApp.Controllers
{
    public class AccountController : Controller
    {
        enum UsersOp
        {
            RegisterUser = 1,
            UpdateUser = 2,
            GetUserByEmail = 3
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        //public IActionResult Register(RegisterViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //        return View(model);

        //    Users user = new Users
        //    {
        //        Username = model.Username,
        //        Email = model.Email,
        //        PasswordHash = HashPassword(model.Password), // Hash function below
        //        RoleId = GetRoleID(model.RequestedRole),       // Always Customer at register by default, For staff After approval update roleIs as Staff and IsApproved -true
        //        RequestedRole = model.RequestedRole,
        //        IsApproved = model.RequestedRole == "Staff" ? false : true,
        //        CreatedAt = DateTime.Now
        //    };

        //    int result = UserDAL.RegisterUser(user,(int)UsersOp.RegisterUser);

        //    if (result > 0)
        //    {
        //        TempData["Message"] = "Registration successful!";
        //        return RedirectToAction("Login");
        //    }
        //    else
        //    {
        //        ViewBag.Error = "Registration failed. Please try again.";
        //        return View(model);
        //    }
        //}

        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            //  Check if email already exists
            var existingUser = UserDAL.GetUserByEmail((int)UsersOp.GetUserByEmail, model.Email);
            if (existingUser != null)
            {
                ViewBag.Error = "Email ID already exists.";
                ModelState.Clear();
                return View(model);
            }

            // Create user object
            Users user = new Users
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = HashPassword(model.Password),
                RoleId = GetRoleID(model.RequestedRole),
                RequestedRole = model.RequestedRole,
                IsApproved = model.RequestedRole == "Staff" ? false : true,
                CreatedAt = DateTime.Now
            };

            int result = UserDAL.RegisterUser(user, (int)UsersOp.RegisterUser);

            if (result > 0)
            {
                ViewBag.Message = "Registration successful!";
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.Error = "Registration failed. Please try again.";
                ModelState.Clear();
                return View(model);
            }
        }

        private string HashPassword(string password)
        {
            
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private int GetRoleID(string roleName)
        {
            
            return roleName switch
            {
                "Admin" => 1,
                "Staff" => 2,
                "Customer" => 3,
                _ => 3
            };
        }
        private string GetRoleName(int roleId)
        {
            return roleId switch
            {
                1 => "Admin",
                2 => "Staff",
                3 => "Customer",
                _ => "Customer"
            };
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = UserDAL.GetUserByEmail((int)UsersOp.GetUserByEmail, model.Email);
            string enteredHash = HashPassword(model.Password); // Again, hash the user input
            if (user == null || enteredHash != user.PasswordHash)
            {

                ViewBag.Error = "Invalid email or password";
                return View(model);
            }

            if (user.RoleId == 2 && !user.IsApproved) // Staff & not approved
            {

                ViewBag.Error = "Your staff account is pending approval";
                return View(model);
            }
            // Build user claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, GetRoleName(user.RoleId)) 
    };

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            //  Sign in with cookie
            await HttpContext.SignInAsync("MyCookieAuth", principal);

            // Login success: store user info in session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("UserRole", GetRoleName(user.RoleId));



            // Redirect based on role
            switch (user.RoleId)
            {
                case 1: // Admin
                    return RedirectToAction("AdminPanel", "Admin");
                case 2: // Staff
                    return RedirectToAction("StaffDashboard", "Staff");
                case 3: // Customer
                    return RedirectToAction("Dashboard", "Customer");
                default:
                    return RedirectToAction("Index", "Home"); // Fallback
            }
        }


        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}
