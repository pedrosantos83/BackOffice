using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyProjectAPI.Models;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.Text;
using System.Text.Json;

namespace MyProjectMVC.Controllers
{
    public class DepartmentsController : Controller
    {

        private readonly IHttpClientFactory _httpClientFactory;

        //private readonly string _apiBaseUrl = "https://localhost:7025";

        public DepartmentsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync("/api/Departments");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var departments = JsonSerializer.Deserialize<List<DepartmentsViewModel>>(
                        json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    return View(departments);
                }
                return View("Error");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });
                        }
        }
        //GET: Complaints/CreateDepartment()
        public async Task<IActionResult> CreateDepartments()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var comp = await client.GetAsync("/api/Departments/Companies");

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
                return View(new CreateDepartmentsDto());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }
        //POST: Departments/Create  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartments(CreateDepartmentsDto dto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var dep = new DepartmentDto
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    CompaniesId = dto.CompanyId
                };

                var json = JsonSerializer.Serialize(dep);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Departments", content);
                if (response.IsSuccessStatusCode)
                {
                    return View("Success");
                }
               return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });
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
        //GET: Complaints/EditDepartments{id}
        public async Task<IActionResult> EditDepartments(Guid id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync($"/api/Departments/{id}");
                var json = await response.Content.ReadAsStringAsync();

                var department = JsonSerializer.Deserialize<DepartmentDto>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(department);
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
        public async Task<IActionResult> EditDepartments(EditDepartmentsDto dto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var dep = new EditDepartmentsDto
                {
                    Id = dto.Id,
                    Name = dto.Name
                };

                var json = JsonSerializer.Serialize(dep);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"/api/Departments/{dto.Id}", content);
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
}
