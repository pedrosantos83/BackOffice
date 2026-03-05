using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using System.Text.Json;

namespace MyProjectMVC.Controllers
{
    public class BackOfficeUsersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BackOfficeUsersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task <IActionResult> GetUsers()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync("/api/BackOfficeUsers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                var backOfficeUsers = JsonSerializer.Deserialize<List<BackOfficeUsersViewModel>>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(backOfficeUsers);
                }
                return View("Error");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }
    }
}
