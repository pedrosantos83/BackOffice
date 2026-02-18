using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;

namespace MyProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {

        private readonly ComplaintsContext _context;
        public LoginController(ComplaintsContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Index()
        {

            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            try
            {
                var user = await _context.BackofficeUsers
                    .Include(c => c.Role)
                    .FirstOrDefaultAsync(cc =>
                cc.Email == model.Email);
                bool isValid = (user !=null && user.Password == model.Password);

                if (user == null)
                { 
                        return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loging in, try again later please." });
   
                }
                var defaultStatus = _context.LogStatuses.FirstOrDefault(s => s.Name == "SUCCESS");

                string detail = isValid ? $"Success. Perfil: {user.Role.Name} ": $"Fail, error password";

                var log = new LoginLog
                {
                    Id = Guid.NewGuid(),
                    Time = DateTime.UtcNow,
                    IsSuccess = true,
                    Status = defaultStatus.Id,
                    BackOfficeUserId = user.Id,
                    Motive = detail
                    
                };
                    _context.LoginLogs.Add(log);
                    await _context.SaveChangesAsync();

                if (!isValid) return Unauthorized("invalid Credentials"); 

                    return Ok(new { Message = "Login efetuado com sucesso" });
                
            }
            catch (Exception ex)
            {
         
                
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error showing database, try again later please." });
            }
        }
    }
}
