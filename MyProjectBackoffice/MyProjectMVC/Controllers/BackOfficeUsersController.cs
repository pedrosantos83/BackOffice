using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos.BackOfficeUser;
using MyProjectMVC.Models.Dtos.Department;
using System.Net;
using System.Text;
using System.Text.Json;



namespace MyProjectMVC.Controllers
{
    public class BackOfficeUsersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BackOfficeUsersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> GetUsers(int page =1)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync($"/api/BackOfficeUsers?pageNumber={page}&PageSize=10");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var backOfficeUsers = JsonSerializer.Deserialize<PagedResult<BackOfficeUsersViewModel>>(
                        json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    return View(backOfficeUsers);
                }
                //TempData["Error"] = "An error has occurred";
            }
            catch
            {
                TempData["Error"] = "An error has occurred";

            }
            return RedirectToAction("CreateBackOfficeUsers");
        }

        //GET: BackOfficeUsers/CreateBackOfficeUsers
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

                    return View("BackOfficeUsers", model);
                }
                TempData["Error"] = "An error has occurred";
            }
            catch
            {
                TempData["Error"] = "An error has occurred";
            }
            return RedirectToAction("CreateBackOfficeUsers");
        }

        //GET: BackOfficeUsers/GetDepartmentByCompany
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

        //POST: BackOfficeUsers/Create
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
                var nameValidation = bofu.Name;
                if (!System.Text.RegularExpressions.Regex.IsMatch(nameValidation, @"^[a-zA-ZÀ-ÿ\s'-]+$"))
                {
                    TempData["Error"] = "Invalid Format on name input";
                    return RedirectToAction("CreateBackOfficeUsers", "BackOfficeUsers");
                }
                var numberValidation = dto.Mobilenumber;
                if (!System.Text.RegularExpressions.Regex.IsMatch(numberValidation, @"^[0-9]{9,14}$"))
                {
                    TempData["Error"] = "Invalid Format on mobile number input";
                    return RedirectToAction("CreateBackOfficeUsers", "BackOfficeUsers");
                }

                var passwordValidation = bofu.Password;
                if (passwordValidation.Length < 12)
                {
                    TempData["Error"] = "Invalid Password Format ";
                    return RedirectToAction("CreatetBackOfficeUsers", "BackOfficeUsers");
                }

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

            }

            catch 
            {
                TempData["Error"] = "An error has occurred";
            }
            TempData["Error"] = "Error saving in database, try again later please...";
            return RedirectToAction("CreateBackOfficeUsers");
        }
        public ActionResult Success()
        {
            return View();
        }
        //GET: BackOfficeUsers/{Id}
        public async Task<IActionResult> EditBackOfficeUsers(Guid id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");

                var response = await client.GetAsync($"/api/BackOfficeUsers/{id}");
                var json = await response.Content.ReadAsStringAsync();


                var backofficeuser = JsonSerializer.Deserialize<UserCreateViewModel>(
                    json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                //TempData["Error"] = ErrorMessage;
                TempData["Edit"] = true;
                return View("BackOfficeUsers", backofficeuser);

            }
            catch 
            {
                TempData["Edit"] = true;
                TempData["Error"] = "Error saving in database, try again later please...";
                return RedirectToAction("EditBackOfficeUsers");
            }
        }

        //POST: BackOfficeUsers/{Id}
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditBackOfficeUsers(UserCreateViewModel dto)
        {
            try

            {
                var client = _httpClientFactory.CreateClient("API");

                var bofu = new CreateBackOfficeUsersDto
                {
                    Id = dto.Id,
                    Name = dto.Name.Trim(),
                    Mobilenumber = dto.Mobilenumber.Trim(),
                    Email = dto.Email.Trim(),
                    Password = dto.Password,
                    IsActive = dto.IsActive,
                    RoleId = dto.RoleId,
                    //RoleName=dto.RoleName,
                    DepartmentId = dto.DepartmentId,

                };
                var nameValidation = bofu.Name;
                if (!System.Text.RegularExpressions.Regex.IsMatch(nameValidation, @"^[a-zA-ZÀ-ÿ\s'-]+$"))
                {
                    TempData["Edit"] = true;
                    TempData["Error"] = "Invalid Format on name input";
                    return RedirectToAction("EditBackOfficeUsers", "BackOfficeUsers");
                }
                var numberValidation = bofu.Mobilenumber;
                if (!System.Text.RegularExpressions.Regex.IsMatch(numberValidation, @"^[0-9]{9,14}$"))
                {
                    TempData["Edit"] = true;
                    TempData["Error"] = "Invalid Format on mobile number input";
                    return RedirectToAction("EditBackOfficeUsers", "BackOfficeUsers");
                }
                var passwordValidation = bofu.Password;
                if (passwordValidation.Length < 12)
                {
                    TempData["Edit"] = true;
                    TempData["Error"] = "Invalid Password Format ";
                    return RedirectToAction("EditBackOfficeUsers", "BackOfficeUsers");
                }

                var json = JsonSerializer.Serialize(bofu);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"/api/BackOfficeUsers/{dto.Id}", content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "User Edited!";
                    return RedirectToAction("Success");
                }
                else if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    TempData["Edit"] = true;
                    TempData["Warning"] = "Aborted : data provided already matches the database";
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    TempData["Edit"] = true;
                    TempData["Warning"] = "Missing or invalid fields.";
                }
                return RedirectToAction("EditBackOfficeUsers");
            }
            catch
            {
                TempData["Edit"] = true;
                TempData["Error"] = "An error has occurred";

            }
            TempData["Edit"] = true;
            TempData["Error"] = "Error saving in database, try again later please...";
            return RedirectToAction("EditBackOfficeUsers");
        }

    }
}

