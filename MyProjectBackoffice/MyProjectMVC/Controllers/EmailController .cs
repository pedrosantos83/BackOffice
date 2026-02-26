using Microsoft.AspNetCore.Mvc;
using MyProjectMVC.Models;
using MyProjectMVC.Models.Dtos;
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
        public async Task<IActionResult> Send(SmtpSettingsViewModel model)
        {
            try
            {


                if (!ModelState.IsValid)
                    return View("Index", model);

                var client = _httpClientFactory.CreateClient("API");

                var dto = new SmtpDto
                {
                    smtpServer = model.smtpServer,
                    smtpPort = model.smtpPort,
                    enableSsl = model.enableSsl,
                    senderName = model.senderName,
                    senderPassword = model.senderPassword,
                    senderEmail = model.senderEmail,
                    lastReceiver = model.lastReceiver
                };

                var json = JsonSerializer.Serialize(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/api/Email/send", content);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    TempData["Success"] = "Email sent successfully!";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    TempData["Warning"] = "The provided SMTP data already exists.";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    TempData["Error"] = "Failed to send email.";
                }
                else
                {
                    TempData["Error"] = "Unexpected server error.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error sending email.." });
            }
        }
    }
}

