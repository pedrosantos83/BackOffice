using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.Text;
using System.Text.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace MyProjectMVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        //GET: Complaints/LogIn
        public IActionResult Index()
        {

            return View("Login");

        }
        //POST: Complaints/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LogInDto dto)
        {

            try
            {
                var client = _httpClientFactory.CreateClient("API");
                var login = new LogInDto
                {
                    Email = dto.Email.Trim(),
                    Password = dto.Password.Trim(),
                };


                var json = JsonSerializer.Serialize(login);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Login", content);
                if (response.IsSuccessStatusCode)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Email, dto.Email),
                        new Claim(ClaimTypes.Role,"Admin")
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true
                    };
                    await HttpContext.SignInAsync("CookieAuth",
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);
                    return RedirectToAction("Index", "Home");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    TempData["Error"] = "ACCESS BLOCKED: 3 failed attempts. Try again in 15 min.";
                }
                TempData["Error"] = "Invalid Attempt.";
                return RedirectToAction("Index", "Login");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }

        public IActionResult Logout()
        {
            TempData["Message"] = "Goodbye for Now! \nYou've successfully signed out on this device";

            return View();
     

        }

        [HttpPost]
        public async Task<IActionResult> LogoutPage()
        {
            await HttpContext.SignOutAsync("CookieAuth");

            return RedirectToAction("Logout");

        }
    }
}
