using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models.ViewModel;
using MyProjectAPI.Models;
using System.Formats.Asn1;
using MyProjectAPI.Models.Dtos;
using Microsoft.Identity.Client;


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
                return StatusCode(500, "Internal server error");

            }
        }
        [HttpGet("UsersData")]
        public async Task<ActionResult> GetUsersData()
        {


            var result = new UserDataViewModel
            {
                Roles = _context.Roles.Select(r => new RoleDto { Id = r.Id, Name = r.Name }).OrderBy(p => p.Name).ToList(),
                Companys = _context.Companies.Select(r => new CompanyDto { Id = r.Id, Name = r.Name }).ToList()

            };

            return Ok(result);
        }
        [HttpGet("GetDepartmentbyCompany/{companyId}")]
        public async Task<IActionResult> GetDepartmentbyCompany(Guid companyId)
        {
            try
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
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPost]
        public async Task<ActionResult<CreateBackOfficeUsersDto>> CreateBackOfficeUsers([FromBody] CreateBackOfficeUsersDto backUser)
        {
            if (string.IsNullOrWhiteSpace(backUser.Name) ||
              string.IsNullOrWhiteSpace(backUser.Email) ||
              string.IsNullOrWhiteSpace(backUser.Mobilenumber))
            {
                return BadRequest(new { message = "Missing or invalid fields" });
            }

            try
            {
                var exists = await _context.BackofficeUsers.AnyAsync(b => b.Email.ToLower() == backUser.Email.ToLower());
                if (exists)
                    return Conflict("Existed Name");


                var role = await _context.Roles
                    .FirstOrDefaultAsync(r => r.Id == backUser.RoleId);


                if (role == null)
                    return BadRequest("Invalid Role");


                if (role.Name == "Admin" || role.Name == "Analist")
                {
                    var departmentInternal = await _context.Departments.FirstAsync(d => d.Name == "Internal");

                    backUser.DepartmentId = departmentInternal.Id;

                }

                var backofUser = new BackofficeUser
                {
                    Id = backUser.Id,
                    Name = backUser.Name.Trim(),
                    Mobilenumber = backUser.Mobilenumber.Trim(),
                    Email = backUser.Email.Trim(),
                    RoleId = backUser.RoleId,
                    DepartmentId = backUser.DepartmentId,
                    Password = backUser.Password,
                    IsActive = backUser.IsActive

                };
                _context.BackofficeUsers.Add(backofUser);

                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error");
            }

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EditBackOfficeUserDto>> GetBackOfficeUserId(Guid id)
        {
            try
            {
                var backOfficeUserId = await _context.BackofficeUsers.FindAsync(id);
                if (backOfficeUserId == null)
                {
                    return NotFound();
                }
                return Ok(backOfficeUserId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<BackOfficeUsersViewModel>> EditBackOfficeUser(Guid id, [FromBody] BackOfficeUsersViewModel backofficeUser)
        {
            try
            {
                var exists = await _context.BackofficeUsers.AnyAsync(b => b.Name.ToLower() == backofficeUser.Name.ToLower());

                if (exists)
                    return BadRequest("Existed category");

                var backofUser = await _context.BackofficeUsers.FindAsync(id);
                {
                    //backofUser.Id = backofficeUser.Id;
                    backofUser.Name = backofficeUser.Name;
                    backofUser.Mobilenumber = backofficeUser.Mobilenumber;
                    backofUser.Email = backofficeUser.Email;
                    //backofUser.RoleId = backofficeUser.RoleId,
                    //backofUser.DepartmentId = backofficeUser.DepartmentId,
                    //backofUser.Password = backofficeUser.Password,
                    //backofUser.IsActive = backofficeUser.IsActive

                };
                _context.BackofficeUsers.Add(backofUser);

                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}

