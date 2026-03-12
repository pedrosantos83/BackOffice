using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models.ViewModel;
using MyProjectAPI.Models;
using System.Formats.Asn1;
using MyProjectAPI.Models.Dtos;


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
            try
            {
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

                }).ToList();

                return Ok(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }
        [HttpGet("UsersData")]
        public async Task<ActionResult> GetUsersData()
        {

            //var roles = await _context.Roles.ToListAsync();
            //var data = await _context.Departments.Include(c => c.Company).ToListAsync();

            var result = new UserDataViewModel
            {
                Roles = _context.Roles.Select(r => new RoleDto { Id = r.Id, Name = r.Name }).OrderBy(p => p.Name).ToList(),
                //Departments = _context.Departments.Select(r => new DepartmentsDto { Id = r.Id, Name = r.Name }).ToList(),
                Companys = _context.Companies.Select(r => new CompanyDto { Id = r.Id, Name = r.Name }).ToList()

            };

            return Ok(result);
        }
        [HttpGet("GetDepartmentbyCompany/{companyId}")]
        public async Task<IActionResult> GetDepartmentbyCompany(Guid companyId)
        {
            var companies = await _context.Departments
            .Where(cc => cc.CompanyId == companyId)
            .Select(cc => new DepartmentsDto
            {
                Id = cc.Id,
                Name = cc.Name,
                CompanyId = cc.CompanyId
                
            })
            .OrderBy(c => c.Name)
            .ToListAsync();

            return Ok(companies);
        }

        [HttpPost]
        public async Task<ActionResult<CreateBackOfficeUsersDto>> CreateBackOfficeUsers([FromBody] CreateBackOfficeUsersDto backUser)
        {

            //try
            //{
            //    var exists = await _context.BackofficeUsers.AnyAsync(b => b.Name.ToLower() == backUser.Name.ToLower());
            //    if (exists)
            //        return Conflict("Existed Name");

            var backofUser = new BackofficeUser
            {
                Id = backUser.Id,
                Name = backUser.Name,
                Mobilenumber = backUser.Mobilenumber,
                Email = backUser.Email,
                RoleId = backUser.RoleId,
                DepartmentId = backUser.DepartmentId,
                Password = backUser.Password,
                IsActive = backUser.IsActive

            };
            _context.BackofficeUsers.Add(backofUser);

            await _context.SaveChangesAsync();

            return Ok();
            //    }
            //catch ( Exception ex) 
            //{
            //    Console.WriteLine(ex);
            //    return BadRequest("Error saving in database, try again later please...");
        }

        
    }

}

