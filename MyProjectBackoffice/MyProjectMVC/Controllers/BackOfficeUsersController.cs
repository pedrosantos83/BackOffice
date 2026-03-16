using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models.Dtos;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.Net;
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
        public async Task<IActionResult> GetUsers()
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
                TempData["Error"] = "An error has occurred";
            }
            catch
            {
                TempData["Error"] = "An error has occurred";

            }
            return RedirectToAction("CreateBackOfficeUsers");
        }

        //GET 
        public async Task<IActionResult> CreateBackOfficeUsers()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");
                var response = await client.GetAsync("api/BackOfficeUsers/UsersData");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var data = JsonSerializer.Deserialize<UserDataViewModel>(
                        json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    var model = new UserCreateViewModel
                    {
                        Roles = data.Roles,
                        Companys = data.Companys,
                    };

                    return View(model);
                }
                TempData["Error"] = "An error has occurred";
            }
            catch
            {
                TempData["Error"] = "An error has occurred";
            }
            return RedirectToAction("CreateBackOfficeUsers");
        }

        public async Task<IActionResult> GetDepartmentbyCompany(Guid companyId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");
                var response = await client.GetFromJsonAsync<List<DepartmentsDtoMVC>>($"api/BackOfficeUsers/GetDepartmentbyCompany/{companyId}");

                return Json(response);
            }
            catch
            {
                TempData["Error"] = "An error has occurred";
            }
            return RedirectToAction("CreateBackOfficeUsers");
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBackOfficeUsers(UserCreateViewModel dto)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");
                var bofu = new CreateBackOfficeUsersDto
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name.Trim(),
                    Mobilenumber = dto.Mobilenumber.Trim(),
                    Email = dto.Email.Trim(),
                    Password = Guid.NewGuid().ToString(format: "N").Substring(0, 12),
                    RoleId = dto.RoleId,
                    DepartmentId = dto.DepartmentId,
                    IsActive = true
                };

                var json = JsonSerializer.Serialize(bofu);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/BackOfficeUsers", content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "User Created!";
                    return RedirectToAction("Success");
                }
                else if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    TempData["Warning"] = "Aborted : data provided already matches the database";
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    TempData["Warning"] = "Missing or invalid fields.";
                }
                TempData["Error"] = "An error has occurred";
            }

            catch (Exception ex)
            {
                TempData["Error"] = "An error has occurred";
            }

            return RedirectToAction("CreateBackOfficeUsers", new { ErrorMessage = "Error saving in database, try again later please..." });
        }
        public ActionResult Success()
        {
            return View();
        }
    }
}

