using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using System.Text.Json;

namespace MyProjectMVC.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly HttpClient _http;

        private readonly string _apiBaseUrl = "https://localhost:7025";

        public CategoriesController()
        {
            _http = new HttpClient();
        }
        public async Task <IActionResult> Index()
        {
            var response = await _http.GetAsync("https://localhost:7025/api/Categories");
            var json = await response.Content.ReadAsStringAsync();

            var categories = JsonSerializer.Deserialize<List<CategoryViewModel>>(
                json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return View(categories);
        }
    }
}
