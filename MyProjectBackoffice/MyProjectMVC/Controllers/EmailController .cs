using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text;
using System.Text.Json;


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
            var client = _httpClientFactory.CreateClient("API");
            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/Email/configure", content);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                TempData["Success"] = "Email sent successfully!";
                TempData["ShowReset"] = true;

            }
            else if (response.StatusCode == HttpStatusCode.Conflict)
            {
                TempData["Warning"] = "The provided SMTP data already exists.";
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                TempData["Error"] = "Failed to send email.";
            }
            else
            {
                TempData["Error"] = "Unexpected server error.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ValidateToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                TempData["Warning"] = "Token is required";
                return RedirectToAction("ValidateToken");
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
                }
                else if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    TempData["Warning"] = "Aborted: data provided already matches the database";
                }
                else
                {
                    TempData["Error"] = "An error has occurred";
                }
            }
            catch
            {
                TempData["Error"] = "An error has occurred";
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Restart()
        {
            var client = _httpClientFactory.CreateClient("API");
            var response = await client.DeleteAsync("/api/Email/restart/");

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Configuration cleared successfully.";
            }
            else
            {
                TempData["Error"] = "An error occurred while restarting.";
            }
            return RedirectToAction("Index");
        }
    }
}

