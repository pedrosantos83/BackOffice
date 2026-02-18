using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.Text;
using System.Text.Json;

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
        public async Task <IActionResult> Login(LogInDto dto)
        {
            try { 
            var client = _httpClientFactory.CreateClient("API");
            var login = new LogInDto
            {
                Email = dto.Email,
                Password = dto.Password,
            };


                var json = JsonSerializer.Serialize(login);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Login", content);
                if (response.IsSuccessStatusCode)
                {
                    return View("Success");
                }
                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Login", "Login", new { ErrorMessage = "test.." });

                }
                return View("Error");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }
    }
}
