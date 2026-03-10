using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models.Dtos;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;



namespace MyProjectMVC.Controllers
{
    public class BackOfficeUsersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BackOfficeUsersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task <IActionResult> GetUsers()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync("/api/BackOfficeUsers");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                var backOfficeUsers = JsonSerializer.Deserialize<List<BackOfficeUsersViewModel>>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(backOfficeUsers);
                }
                return View("Error");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }

       //GET 
       public async Task<IActionResult> CreateBackOfficeUsers()
        {
            var client = _httpClientFactory.CreateClient("API");
            var response = await client.GetAsync("api/BackOfficeUsers/UsersData");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                var roles = JsonSerializer.Deserialize<List<RoleDtoMVC>>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                ViewData["RoleId"] = new SelectList(roles, "Id", "Name");

                //ViewBag.Roles = new SelectList(roles, "Id", "Name");
                return View(new TestDto());
            }
            return View("Error");
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBackOfficeUsers (CreateBackOfficeUsersDto dto)
        {
           
                var client = _httpClientFactory.CreateClient("API");
                var bofu = new CreateBackOfficeUsersDto
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Mobilenumber = dto.Mobilenumber,
                    Email = dto.Email,
                    Password = Guid.NewGuid().ToString(format: "N").Substring(0, 12),
                    RoleName = dto.RoleName,
                    DepartmentName = dto.DepartmentName,
                    IsActive = true
                };
          
            var json = JsonSerializer.Serialize(bofu);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/BackOfficeUsers", content);

            return View(response);
        }
    }
}
