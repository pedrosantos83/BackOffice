using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;



namespace MyProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : Controller
    {
        private readonly ComplaintsContext _context;
        public CompaniesController(ComplaintsContext context)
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
        public async Task<ActionResult<CreateCompaniesDto>> CreateCompany([FromBody] CreateCompaniesDto company)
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
        [HttpPut("{id}")]
        public async Task<ActionResult<CompaniesDto>> EditCompanies (Guid id, [FromBody] EditCompaniesDto editcompany)
        {
            var company = await _context.Companies.FindAsync(id);

            company.Id = editcompany.Id;
            company.Name = editcompany.Name;

             await _context.SaveChangesAsync();

            return Ok();

        }
    }
}

