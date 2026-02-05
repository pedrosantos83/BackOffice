using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;
using MyProjectMVC.Models.Dtos;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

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
        public IActionResult Index()
        {
            var data = _context.Departments
               .Include(c => c.Company)
               .Select(c => new DepartmentsViewModel
               {
                Id = c.Id,
                Name = c.Name,
                CompanyName=c.Company.Name
               })
               .ToList();
                        
            return Ok(data);
        }
        [HttpPost]
        public async Task<ActionResult> CreateDepartment(CreateDepartmentsDto department)
        {
            foreach (var comp in department.CompaniesId)
            {
                var detest = new Department
                {
                    Id = Guid.NewGuid(),
                    Name = department.Name,
                    CompanyId = comp
                };

            _context.Departments.Add(detest);
                
            };

            await _context.SaveChangesAsync();

            return Ok();
        }
        [HttpGet("Companies")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompanies()
        {

            return await _context.Companies.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetDepartmentId (Guid id)
        {
            var department = await _context.Departments.FindAsync(id);
            if(department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Department>> EditDepartments (Guid id, [FromBody] Department editDepartment)
        {
            var depart = await _context.Departments.FindAsync(id);

            //depart.Id = editDepartment.Id;
            depart.Name = editDepartment.Name;

            await _context.SaveChangesAsync();

            return Ok();

        }
    }
 }
