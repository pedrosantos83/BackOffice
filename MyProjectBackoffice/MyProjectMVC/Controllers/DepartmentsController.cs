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

        private readonly HttpClient _http;

        private readonly string _apiBaseUrl = "https://localhost:7025";

        public DepartmentsController()
        {
            _http = new HttpClient();
        }

        public async Task<IActionResult> Index()
        {
            var response = await _http.GetAsync("https://localhost:7025/api/Departments");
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
        //GET: Complaints/CreateDepartment()
        public async Task<IActionResult> CreateDepartments()
        {
            var comp = await _http.GetAsync("https://localhost:7025/api/Departments/Companies");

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
        //POST: Companies/Create  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartments(CreateDepartmentsDto dto)
        {
            var dep = new DepartmentDto
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                CompaniesId = dto.CompanyId
            };

            var json = JsonSerializer.Serialize(dep);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("https://localhost:7025/api/Departments", content);
            if (response.IsSuccessStatusCode)
            {
                return View("Success");
            }
            return View("Error");
        }
        public ActionResult Success()
        {
            return View();
        }
        //GET: Complaints/EditDepartments{id}
        public async Task<IActionResult> EditDepartments(Guid id)
        {
            var response = await _http.GetAsync($"https://localhost:7025/api/Departments/{id}");
            var json = await response.Content.ReadAsStringAsync();

            var department = JsonSerializer.Deserialize<DepartmentDto>(
                json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return View(department);
        }
        //POST: Complaints/EditDepartments{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDepartments(EditDepartmentsDto dto)
        {
            var dep = new EditCompaniesDto
            {
                Id = dto.Id,
                Name = dto.Name
            };

            var json = JsonSerializer.Serialize(dep);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PutAsync($"https://localhost:7025/api/Departments/{dto.Id}", content);
            {
                return View("Success");
            }
        }

    }


}
