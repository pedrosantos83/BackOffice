using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;
using MyProjectAPI.Models.Dtos;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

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

        //GetAll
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
        //public async Task<IActionResult> Index(int pageNumber =1, int pageSize = 10 )
        //{
        //    try
        //    {
                
        //        var client = _httpClientFactory.CreateClient("API");

        //        var response = await client.GetAsync(requestUri: $"/api/Companies?pageNumber={pageNumber}&pageSize={pageSize}");
        //        var json = await response.Content.ReadAsStringAsync();

        //        var companies = JsonSerializer.Deserialize<PagedResponse<CompanyViewModel>>(
        //            json, new JsonSerializerOptions
        //            {
        //                PropertyNameCaseInsensitive = true
        //            });


        //        return View(companies);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex);
        //        return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

        //    }
        //}
        //GET: Complaints/CreateCompanies()
        public IActionResult CreateCompanies(string? ErrorMessage)
        {
            TempData["Error"] = ErrorMessage;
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
                    Name = dto.Name.Trim()
                };
                var nameValidation = comp.Name;
                if (!System.Text.RegularExpressions.Regex.IsMatch(nameValidation, @"^[a-zA-ZÀ-ÿ\s'-]+$"))
                {

                    return RedirectToAction("CreateCompanies", "Companies", new { ErrorMessage = "Invalid Format on name input" });
                }


                var json = JsonSerializer.Serialize(comp);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Companies", content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Company Created";
                    return View("Success");
                }
                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("CreateCompanies", "Companies", new { ErrorMessage = "Duplicated Companies..." });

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
        public async Task<IActionResult> EditCompanies(Guid id, string? ErrorMessage)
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
                TempData["Error"] = ErrorMessage;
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
                    Name = dto.Name.Trim()
                };
                var nameValidation = comp.Name;
                if (!System.Text.RegularExpressions.Regex.IsMatch(nameValidation, @"^[a-zA-ZÀ-ÿ\s'-]+$"))
                {

                    return RedirectToAction("CreateCategories", "Categories", new { ErrorMessage = "Invalid Format on name input" });
                }


                var json = JsonSerializer.Serialize(comp);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"/api/Companies/{dto.Id}", content);
                if (!response.IsSuccessStatusCode)
                {
                    return RedirectToAction("EditCompanies", "Companies", new { ErrorMessage = "Same Name, please put a new one..." });

                }
                {
                    TempData["Message"] = "Company Edited";
                    return View("Success");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }
        //GET:Companies/Details
        public async Task<IActionResult> GetCompanyDetails(Guid id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync($"/api/Companies/{id}/details");
                var json = await response.Content.ReadAsStringAsync();

                var company = JsonSerializer.Deserialize<CompaniesDetailsViewModel>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                //TempData["Error"] = ErrorMessage;
                return View(company);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }
    }
};


