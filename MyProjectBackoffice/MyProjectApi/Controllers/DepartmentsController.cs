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
            try
            {
                var data = _context.Departments
                   .Include(c => c.Company)
                   .Select(c => new DepartmentsViewModel
                   {
                       Id = c.Id,
                       Name = c.Name,
                       CompanyName = c.Company.Name
                   })
                   .ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, try again later please..." });

            }
        }
        [HttpPost]
        public async Task<ActionResult> CreateDepartment(CreateDepartmentsDto department)
        {
            try
            {
             //   var exists = await _context.Departments
             //.AnyAsync(d => d.Name.ToLower() == department.Name.ToLower());

             //   if (exists)
             //       return BadRequest("Existed category");
            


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
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }
        [HttpGet("Companies")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompanies()
        {

            return await _context.Companies.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetDepartmentId(Guid id)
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
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loadind data, try again later please..." });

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
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

            }
        }

    }
}

