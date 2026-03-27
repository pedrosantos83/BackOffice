using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;
using MyProjectAPI.Models.Dtos.BackOfficeUser;
using MyProjectAPI.Models.Dtos.Company;
using MyProjectAPI.Models.Dtos.Department;
using MyProjectAPI.Services;
using System.Data;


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
        public async Task<ActionResult<PagedResult<BackofficeUser>>> GetUsers([FromQuery] PaginationParams parameters)
        {
            try
            {
                var data = await _context.BackofficeUsers
                    .Include(c => c.Role)
                    .Include(c => c.Department)
                        .ThenInclude(cc => cc.Company)
                    .OrderBy(p => p.Name)
                    .Select(c => new GetBackOfficeUsers
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Mobilenumber = c.Mobilenumber,
                        Email = c.Email,
                        RoleName = c.Role.Name,
                        DepartmentName = c.Department.Name,
                        CompanyName = c.Department.Company.Name
                    }).ToPagedListAsync(parameters);

                return Ok(data);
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

            var data = await _context.Departments.Where(s => s.CompanyId != null).Distinct().ToListAsync();

            var result = new GetUserData
            {
                Roles = _context.Roles.Select(r => new RoleDto { Id = r.Id, Name = r.Name }).OrderBy(p => p.Name).ToList(),
                Companys = _context.Companies.Where(c => c.Departments.Any()).Select(c => new CompanyDto { Id = c.Id, CompanyName = c.Name }).ToList()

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
            catch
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
        public async Task<ActionResult<GetBackOfficeUsers>> GetBackOfficeUserId(Guid id)
        {
            try
            {
                var backOfficeUser = await _context.BackofficeUsers
                 .Include(c => c.Role)
                 .Include(c => c.Department)
                     .ThenInclude(cc => cc.Company)
                 .FirstOrDefaultAsync(b => b.Id == id);



                if (backOfficeUser == null)
                {
                    return NotFound();
                }

                var viewModel = new GetBackOfficeUsers
                {
                    Id = backOfficeUser.Id,
                    Name = backOfficeUser.Name,
                    Mobilenumber = backOfficeUser.Mobilenumber,
                    Email = backOfficeUser.Email,

                    Password = backOfficeUser.Password,
                    IsActive = backOfficeUser.IsActive,
                    RoleId = backOfficeUser.RoleId,
                    //RoleName = backOfficeUser.Role.Name,

                    DepartmentId = backOfficeUser.Department.Id,
                    //DepartmentName = backOfficeUser.Department.Name,
                    CompanyId = backOfficeUser.Department.CompanyId,
                    //CompanyName = backOfficeUser.Department.Company.Name,
                    Roles = await _context.Roles.Select(r => new RoleDto { Id = r.Id, Name = r.Name }).OrderBy(p => p.Name).ToListAsync(),
                    Departments = await _context.Departments.Select(r => new DepartmentsDto { Id = r.Id, Name = r.Name, CompanyId = r.CompanyId }).OrderBy(p => p.Name).ToListAsync(),
                    Companys = await _context.Companies.Where(c => c.Departments.Any()).Select(c => new CompanyDto { Id = c.Id, CompanyName = c.Name }).ToListAsync()

                };

                return Ok(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<EditBackOfficeUserDto>> EditBackOfficeUsers(Guid id, [FromBody] EditBackOfficeUserDto backofficeUser)
        {
            if (string.IsNullOrWhiteSpace(backofficeUser.Name) ||
             string.IsNullOrWhiteSpace(backofficeUser.Email) ||
             string.IsNullOrWhiteSpace(backofficeUser.Mobilenumber))
            {
                return BadRequest(new { message = "Missing or invalid fields" });
            }
            try
            {

                var role = await _context.Roles
                      .FirstOrDefaultAsync(r => r.Id == backofficeUser.RoleId);


                if (role == null)
                    return BadRequest("Invalid Role");


                if (role.Name == "Admin" || role.Name == "Analist")
                {
                    var departmentInternal = await _context.Departments.FirstAsync(d => d.Name == "Internal");

                    backofficeUser.DepartmentId = departmentInternal.Id;

                }


                var backofUser = await _context.BackofficeUsers.FindAsync(id);
                {
                    backofUser.Id = backofficeUser.Id;
                    backofUser.Name = backofficeUser.Name;
                    backofUser.Mobilenumber = backofficeUser.Mobilenumber;
                    backofUser.Email = backofficeUser.Email;
                    backofUser.RoleId = backofficeUser.RoleId;
                    backofUser.DepartmentId = backofficeUser.DepartmentId;
                    backofUser.Password = backofficeUser.Password;
                    backofUser.IsActive = backofficeUser.IsActive;

                }
                ;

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

