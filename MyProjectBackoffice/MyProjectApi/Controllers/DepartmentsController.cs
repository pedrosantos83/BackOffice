using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos.Department;
using MyProjectAPI.Services;

namespace MyProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly ComplaintsContext _context;
        public DepartmentsController(ComplaintsContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task <ActionResult<PagedResult<GetDepartments>>> Index([FromQuery] PaginationParams parameters)
        {
            try
            {
                var result = await _context.Departments
                   .Include(c => c.Company)
                   .OrderBy(i => i.Name)
                   .Select(c => new GetDepartments
                   {
                       Id = c.Id,
                       Name = c.Name,
                       CompanyName = c.Company.Name
                   })
                   .ToPagedListAsync(parameters);

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error");

            }
        }
        [HttpPost]
        public async Task<ActionResult> CreateDepartment(CreateDepartmentsDto department)
        {
            try
            {


                foreach (var comp in department.CompaniesId)
                {
                    var exists = await _context.Departments
                  .AnyAsync(d => d.Name.ToLower() == department.Name.ToLower() && d.CompanyId == comp);
                    if (exists)
                        return BadRequest("Existed category");

                    var detest = new Department
                    {
                        Id = Guid.NewGuid(),
                        Name = department.Name,
                        CompanyId = comp
                    };


                    _context.Departments.Add(detest);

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
        [HttpGet("Companies")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompanies()
        {

            return await _context.Companies.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentsDto>> GetDepartmentId(Guid id)
        {
            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department == null)
                {
                    return NotFound();
                }
                return Ok(department);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error");

            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Department>> EditDepartments(Guid id, [FromBody] Department editDepartment)
        {
            try
            {
                var exists = await _context.Departments
             .AnyAsync(d => d.Name.ToLower() == editDepartment.Name.ToLower());

                if (exists)
                    return BadRequest("Existed department");
                var depart = await _context.Departments.FindAsync(id);

                //depart.Id = editDepartment.Id;
                depart.Name = editDepartment.Name;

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

