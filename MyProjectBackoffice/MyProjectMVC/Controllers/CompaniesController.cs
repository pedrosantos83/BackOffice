using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using MyProjectMVC.Models.Dtos;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using MyProjectMVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;

namespace MyProjectMVC.Controllers
{
    public class CompaniesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        //private readonly string _apiBaseUrl = "https://localhost:7025";

        public CompaniesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync("/api/Companies");
                var json = await response.Content.ReadAsStringAsync();

                var companies = JsonSerializer.Deserialize<List<CompanyViewModel>>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(companies);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }
        //GET: Complaints/CreateCompanies()
        public IActionResult CreateCompanies()
        {
            //var cat = await _http.GetAsync("https://localhost:7025/api/Companies/Categories");

            //if (cat.IsSuccessStatusCode)
            //{
            //    var data = await cat.Content.ReadAsStringAsync();

            //    var categories = JsonSerializer.Deserialize<List<CategoryDto>>(
            //       data, new JsonSerializerOptions
            //       {
            //           PropertyNameCaseInsensitive = true
            //       });
            //    categories.Insert(0, new CategoryDto
            //    {
            //        Id = Guid.Empty,
            //        Name = "--None--"
            //    });
            //    ViewBag.Categories = new SelectList(categories, "Id", "Name");
            //}
            return View(new CreateCompaniesDto());
        }
        //POST: Companies/Create  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCompanies(CompaniesDto dto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");
                var comp = new CompaniesDto
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name
                };

                var json = JsonSerializer.Serialize(comp);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Companies", content);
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

        //GET: Complaints/EditCompanies{id}
        public async Task<IActionResult> EditCompanies(Guid id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync($"/api/Companies/{id}");
                var json = await response.Content.ReadAsStringAsync();

                var company = JsonSerializer.Deserialize<CompaniesDto>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(company);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }

        //POST: Complaints/EditCompanies{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCompanies(EditCompaniesDto dto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");
                var comp = new EditCompaniesDto
                {
                    Id = dto.Id,
                    Name = dto.Name
                };

                var json = JsonSerializer.Serialize(comp);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"/api/Companies/{dto.Id}", content);
                {
                    return View("Success");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }
    }
};


