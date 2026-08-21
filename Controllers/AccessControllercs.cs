using Microsoft.AspNetCore.Mvc;

namespace ITEHA3_B33_Deliverable_1.Controllers
{
    public class AccessControllercs : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // For demonstration purposes, we will use hardcoded credentials.
            // In a real application, you would validate against a database or an identity provider.
            if (username == "admin" && password == "password")
            {
                // Redirect to the admin dashboard or home page after successful login
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // If login fails, show an error message
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View();
            }
        }
        public IActionResult Logout()
        {
            // Implement logout logic here (e.g., clear session, cookies, etc.)
            // For demonstration, we will just redirect to the login page.
            return RedirectToAction("Login");
        }
    }
}
