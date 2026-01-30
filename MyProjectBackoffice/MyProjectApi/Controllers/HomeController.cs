using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;

namespace MyProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : Controller
    {
        private readonly ComplaintsContext _context;
        public HomeController(ComplaintsContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var test = _context.Companies.ToList();
            return Ok(test);
        }
        [HttpPost]
        public async Task<ActionResult<CompaniesDto>> CreateCompany([FromBody] CompaniesDto company)
        {
            var comp = new Company
            {
                Id = company.Id,
                Name = company.Name
            };

            _context.Companies.Add(comp);
            await _context.SaveChangesAsync();

            return Ok();

        }
        [HttpPut("{id}")]
        public async Task<ActionResult<CompaniesDto>> EditCompany(Guid id, [FromBody] CompaniesDto editcompany)
        {
            var company = await _context.Companies.FindAsync(id);

            company.Id = editcompany.Id;
            company.Name = editcompany.Name;

            _context.SaveChangesAsync();

            return Ok();

        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CompaniesDto>> GetCompanyId (Guid id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }

            return Ok(company); 
        }
    }
}

