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
                    .FirstOrDefaultAsync(cc =>cc.Email == model.Email);

                if (user == null) return Unauthorized("Invalid Credentials");

                int failsAttempts = await _context.LoginLogs
                    .CountAsync(l => l.BackOfficeUserId == user.Id && !l.IsSuccess && l.Time > DateTime.UtcNow.AddMinutes(-15));
               
               if (failsAttempts >= 3)
                {
                    return StatusCode(403, "Access Blocked: Too many attempts.");
                } 
                
                bool isValid = (user !=null && user.Password == model.Password);


                string detail = isValid ? $"STATUS: SUCCESS  Perfil: {user.Role.Name} ": $"STATUS: FAIL, ATTEMP TO ENTER {model.Email}";

                var log = new LoginLog
                {
                    Id = Guid.NewGuid(),
                    Time = DateTime.UtcNow,
                    IsSuccess = isValid,
                    BackOfficeUserId = user.Id,
                    Motive = detail

                };
                 _context.LoginLogs.Add(log);
                 await _context.SaveChangesAsync();

                if (!isValid) return Unauthorized("invalid Credentials"); 

                    return Ok(new { Message = "Login successfull, UserEmail = user.Email, Role = user.Role.Name" });
                
            }
            catch (Exception ex)
            {
         
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
