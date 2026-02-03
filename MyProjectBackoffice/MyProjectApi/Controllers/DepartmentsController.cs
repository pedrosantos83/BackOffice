using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;
using MyProjectMVC.Models.Dtos;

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
            var test = _context.Departments.ToList();
            return Ok(test);
        }
        [HttpPost]
        public async Task<ActionResult<CreateDepartmentsDto>> CreateDepartment(CreateDepartmentsDto department)
        {
            var dep = new Department
            {
                Id = department.Id,
                Name = department.Name
            };
            _context.Departments.Add(dep);

            
            //var depComp = _context.Departments
            //    .Where(c =>c.CompanyId
            //    //.Select(c =>new Department

            //    {
            //        Id = Guid.NewGuid(),
            //        CompanyId = company.Id,
                    
            //    })
            //.ToList();              
            //_context.Departments.Add(new Department());
           
            await _context.SaveChangesAsync();

            return Ok();
        }
        [HttpGet("Companies")]
        public async Task<ActionResult<IEnumerable<Company>>> GetCompanies()
        {
            return await _context.Companies.ToListAsync();
        }
    }
    }
