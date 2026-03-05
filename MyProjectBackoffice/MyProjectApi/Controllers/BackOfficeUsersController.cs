using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models.ViewModel;
using MyProjectAPI.Models;


namespace MyProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BackOfficeUsersController : ControllerBase
    {
        private readonly ComplaintsContext _context;

        public BackOfficeUsersController(ComplaintsContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BackofficeUser>>> GetUsers()
        {
            try { 
            var data = _context.BackofficeUsers
                .Include(c => c.Role)
                .Include(c => c.Department)
                    .ThenInclude(cc => cc.Company)
                .ToList();

            var viewModel = data.Select(c => new BackOfficeUsersViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Mobilenumber = c.Mobilenumber,
                Email = c.Email,
                RoleName = c.Role.Name,
                DepartmentName = c.Department.Name,
                CompanyName = c.Department.Company.Name
                //.Select(cc => cc.Company.Name).ToList()
            }).ToList();

            return Ok(viewModel);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }

    }
}
