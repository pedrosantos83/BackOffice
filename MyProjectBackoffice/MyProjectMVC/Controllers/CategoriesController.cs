using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos.Category;
using MyProjectMVC.Models.Dtos.Company;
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
        public async Task<IActionResult> Index(int page = 1)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync($"/api/Categories?pageNumber={page}&pageSize=10");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var categories = JsonSerializer.Deserialize<PagedResult<CategoryViewModel>>(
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
        public async Task<IActionResult> CreateCategories(string? ErrorMessage)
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
                TempData["Error"] = ErrorMessage;
                return View("Categories", new CreateCategoriesDto());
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
                    Name = dto.Name.Trim(),
                    CompaniesId = dto.CompaniesId
                };
                if (dep.CompaniesId == null)
                {
                    return RedirectToAction("CreateCategories", "Categories", new { ErrorMessage = "Missed Company..." });

                }
                var nameValidation = dep.Name;
                if (!System.Text.RegularExpressions.Regex.IsMatch(nameValidation, @"^[a-zA-ZÀ-ÿ\s'-]+$"))
                {

                    return RedirectToAction("CreateCategories", "Categories", new { ErrorMessage = "Invalid Format on name input" });
                }


                var json = JsonSerializer.Serialize(dep);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Categories", content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Category Created";
                    return View("Success");
                }
                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("CreateCategories", "Categories", new { ErrorMessage = "Duplicated Categories..." });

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
        //GET: Complaints/EditCategories{id}
        public async Task<IActionResult> EditCategories(Guid id, string? ErrorMessage)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync($"/api/Categories/{id}");
                var json = await response.Content.ReadAsStringAsync();

                var cat = JsonSerializer.Deserialize<CreateCategoriesDto>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                TempData["Edit"] = true;
                TempData["Error"] = ErrorMessage;
                return View("Categories", cat);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });
            }
        }
        //POST: Complaints/EditDepartments{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategories(CategoryDto dto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var cat = new CategoryDto
                {
                    Id = dto.Id,
                    Name = dto.Name.Trim()
                };
                var nameValidation = cat.Name;
                if (!System.Text.RegularExpressions.Regex.IsMatch(nameValidation, @"^[a-zA-ZÀ-ÿ\s'-]+$"))
                {
                    TempData["Edit"] = true;
                    return RedirectToAction("EditCategories", "Categories", new { ErrorMessage = "Invalid Format on name input" });
                }

                var json = JsonSerializer.Serialize(cat);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"/api/Categories/{dto.Id}", content);
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Edit"] = true;
                    return RedirectToAction("EditCategories", "Categories", new { ErrorMessage = "Same Name, please put a new one..." });

                }
                {
                    TempData["Message"] = "Category Edited";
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
}

