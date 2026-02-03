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

namespace MyProjectMVC.Controllers
{
    public class CompaniesController : Controller
    {
        private readonly HttpClient _http;
        
        private readonly string _apiBaseUrl = "https://localhost:7025";

        public CompaniesController()
        {
            _http = new HttpClient();
            //_http.BaseAddress = new Uri(_apiBaseUrl);
        }
        public async Task <IActionResult> Index()
        {
            var response = await _http.GetAsync("https://localhost:7025/api/Home");
            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine(json);

            var companies = JsonSerializer.Deserialize<List<CompanyViewModel>>(
                json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        
            return View(companies);
        }
        //GET: Complaints/CreateCompanies()
        public async Task<IActionResult> CreateCompanies()
        {
            //var cat = await _http.GetAsync("https://localhost:7025/api/Home/Categories");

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
           var comp = new CompaniesDto
            {
                Id = Guid.NewGuid(),
                Name = dto.Name
            };

           var json = JsonSerializer.Serialize(comp);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("https://localhost:7025/api/Home", content);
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

        //GET: Complaints/EditCompanies{id}
        public async Task<IActionResult> EditCompanies(Guid id)
        {
            var response = await _http.GetAsync($"https://localhost:7025/api/Home/{id}");
            var json = await response.Content.ReadAsStringAsync();

            var company = JsonSerializer.Deserialize<CompaniesDto>(
                json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            var cat = await _http.GetAsync("https://localhost:7025/api/Home/Categories");

            if (cat.IsSuccessStatusCode)
            {
                var data = await cat.Content.ReadAsStringAsync();

                var categories = JsonSerializer.Deserialize<List<CategoryDto>>(
                   data, new JsonSerializerOptions
                   {
                       PropertyNameCaseInsensitive = true
                   });
                categories.Insert(0, new CategoryDto
            {
                Id = Guid.Empty,
                Name = "--None--"
            });
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
            return View(company);
        }

        //POST: Complaints/EditCompanies{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCompanies (EditCompaniesDto dto)
        {
            var comp = new EditCompaniesDto
            {
                Id = dto.Id,
                Name = dto.Name
            };

            var json = JsonSerializer.Serialize(comp);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PutAsync($"https://localhost:7025/api/Home/{dto.Id}", content);
            {
                return View("Success");
            }
        }


    };


}
