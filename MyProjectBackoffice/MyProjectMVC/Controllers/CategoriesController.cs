using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.Net.Http;
using System.Text;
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
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                var categories = JsonSerializer.Deserialize<List<CategoryViewModel>>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(categories);
                }
                return View("Error");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }
        //GET: Complaints/CreateCategory()
        public async Task<IActionResult> CreateCategories()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var comp = await client.GetAsync("/api/Categories/Companies");

                if (comp.IsSuccessStatusCode)
                {
                    var data = await comp.Content.ReadAsStringAsync();

                    var companies = JsonSerializer.Deserialize<List<CompaniesDto>>(
                       data, new JsonSerializerOptions
                       {
                           PropertyNameCaseInsensitive = true
                       });

                    ViewBag.Companies = new MultiSelectList(companies, "Id", "Name");
                }
                return View(new CreateCategoriesDto());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }
        //POST: Categories/Create  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategories(CreateCategoriesDto dto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var dep = new CategoryDto
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    CompaniesId = dto.CompaniesId
                };

                var json = JsonSerializer.Serialize(dep);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Categories", content);
                if (response.IsSuccessStatusCode)
                {
                    return View("Success");
                }
                return View("Error");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }
        public ActionResult Success()
        {
            return View();
        }
    }
}
