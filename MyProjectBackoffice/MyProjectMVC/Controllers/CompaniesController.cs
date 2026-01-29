using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http;
using System.Text.Json;
using MyProjectMVC.Views.Companies;

namespace MyProjectMVC.Controllers
{
    public class CompaniesController : Controller
    {
        private readonly HttpClient _http;
        
        private readonly string _apiBaseUrl = "https://localhost:7025";

        public CompaniesController()
        {
            _http = new HttpClient();
            _http.BaseAddress = new Uri(_apiBaseUrl);
        }
        public async Task <IActionResult> Index()
        {
            var response = await _http.GetAsync("api/companies");
            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine(json);

            var companies = JsonSerializer.Deserialize<List<CompanyViewModel>>(json);
                    
            return View(companies);
        }

    }
}
