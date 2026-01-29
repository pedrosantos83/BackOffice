using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http;
using System.Text.Json;
using MyProjectMVC.Views.Companies;
using MyProjectMVC.Models.Dtos;
using System.Reflection.Metadata.Ecma335;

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
       
    [HttpPost]
    [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompaniesDto dto)
        {
            var response = await _http.PostAsync("https://localhost:7025/api/Home", dto);
            var json = await response.Content.ReadAsStringAsync();

            return View(json);
        }
        
    };


}
