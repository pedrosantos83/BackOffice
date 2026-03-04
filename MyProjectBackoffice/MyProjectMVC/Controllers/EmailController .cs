using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace MyProjectMVC.Controllers
{

    public class EmailController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EmailController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Configure(SmtpSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {


                try
                {
                    var client = _httpClientFactory.CreateClient("API");
                    var json = JsonSerializer.Serialize(model);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync("/api/Email/configure", content);

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        TempData["Success"] = "Email sent successfully!";
                        TempData["ShowReset"] = true;
                        TempData["ShowTokenForm"] = true;

                    }
                    else if (response.StatusCode == HttpStatusCode.Conflict)
                    {
                        TempData["Warning"] = "Aborted : data provided already matches the database";
                    }
                    else if (response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        TempData["Warning"] = "Failed to send email.";
                    }
                    else if (response.StatusCode == HttpStatusCode.InternalServerError)
                    {
                        TempData["Error"] = "An error has occurred.";
                    }
                    else
                    {
                        TempData["Error"] = "Unexpected server error.";
                    }
                    return View("Index", model);
                }
                catch
                {
                    TempData["Error"] = "An error has occurred";
                }
                TempData["Warning"] = "Please fill all mandatory fields with valid values";
                return View("Index", model);
            }
            return RedirectToAction("Index");
        }



        [HttpPost]
        public async Task<IActionResult> ValidateToken(string token)
        {
            TempData["ShowTokenForm"] = true;

            if (string.IsNullOrWhiteSpace(token))
            {
                TempData["Warning"] = "Token is required";
                return RedirectToAction("Index",token );
            }
            try
            {
                var client = _httpClientFactory.CreateClient("API");
                var json = JsonSerializer.Serialize(token);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Email/validate", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "SMTP updated";

                }
                else if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    TempData["Warning"] = "Invalid token";
                    TempData["TokenValue"] = token;
                    
                }
                else if (response.StatusCode == HttpStatusCode.Conflict)
                {
                   TempData["Warning"] = "Aborted: data provided already matches the database";
                   TempData["TokenValue"] = token;
                    
                }
                else if (response.StatusCode == HttpStatusCode.InternalServerError)
                {
                    TempData["Error"] = "An error has occurred.";
                }
                else
                {
                    TempData["Error"] = "An error has occurred";
                    TempData["TokenValue"] = token;
                       
                }
            }
            catch
            {
                TempData["Error"] = "An error has occurred(try catch)";
                TempData["TokenValue"] = token;
                
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Restart()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("API");
                var response = await client.DeleteAsync("/api/Email/restart/");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Process restarted.";
                    TempData.Remove("ShowReset");

                }
                else
                {
                    TempData["Error"] = "An error occurred while restarting.";
                }
            }
            catch
            {
                TempData["Error"] = "An error has occurred";
            }
            return RedirectToAction("Index");
        }
    }
}

