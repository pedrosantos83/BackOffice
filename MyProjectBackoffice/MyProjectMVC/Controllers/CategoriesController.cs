using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using System.Net.Http;
using System.Text.Json;

namespace MyProjectMVC.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        //private readonly string _apiBaseUrl = "https://localhost:7025";

        public CategoriesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync("/api/Categories");
                var json = await response.Content.ReadAsStringAsync();

                var categories = JsonSerializer.Deserialize<List<CategoryViewModel>>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(categories);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }
    }
}
