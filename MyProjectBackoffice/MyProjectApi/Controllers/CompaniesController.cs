using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;
using MyProjectAPI.Models.ViewModel;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;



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
        public async Task<IActionResult> Index([FromQuery] QueryStringParameters p)
        {
            try
            {
                //var test = _context.Companies.ToList();
                //return Ok(test);
                var query = _context.Companies.OrderBy(i => i.Name);

                var totalCompanies = await query.CountAsync();

                var itens = await query
                     .Skip((p.PageNumber - 1) * p.PageSize)
                     .Take(p.PageSize)
                     .ToListAsync();

                var response = new
                {
                    total = totalCompanies,
                    lastPage = p.PageNumber,
                    Itens = itens
                };

                return Ok(response);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return BadRequest("Error access database, try again later please...");
            }
        }
        [HttpPost]
        public async Task<ActionResult<CreateCompaniesDto>> CreateCompany([FromBody] CreateCompaniesDto company)
        {
            try
            {
                var exists = await _context.Companies
                 .AnyAsync(d => d.Name.ToLower() == company.Name.ToLower());

                if (exists)
                    return Conflict("Existed category");
                var comp = new Company
                {
                    Id = company.Id,
                    Name = company.Name
                };
                _context.Companies.Add(comp);

                await _context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return BadRequest("Error saving in database, try again later please..." );

            }

        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CompaniesDto>> GetCompanyId(Guid id)
        {
            try
            {
                var company = await _context.Companies.FindAsync(id);
                if (company == null)
                {
                    return NotFound();
                }

                return Ok(company);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return BadRequest("Error saving in database, try again later please...");

            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<CompaniesDto>> EditCompanies(Guid id, [FromBody] EditCompaniesDto editcompany)
        {
            try
            {
                var exists = await _context.Companies
                   .AnyAsync(d => d.Name.ToLower() == editcompany.Name.ToLower());

                if (exists)
                    return BadRequest("Existed category");
                var company = await _context.Companies.FindAsync(id);

                company.Id = editcompany.Id;
                company.Name = editcompany.Name;

                await _context.SaveChangesAsync();

                return Ok();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return BadRequest("Error saving in database, try again later please...");

            }
        }
        [HttpGet("{id}/details")]
        public async Task<ActionResult<CompaniesDetailsViewModel>> GetCompanyDetails(Guid id)
        {
            try
            {
                var company = await _context.Companies
                    .Include(c => c.CompanyCategories)
                        .ThenInclude(cc => cc.Category)
                    .Include(c => c.Departments)
                   .Where(c => c.Id == id)
                   .Select(c => new CompaniesDetailsViewModel
                   {
                       CompanyID = c.Id,
                       CompanyName = c.Name,
                       DepartmentName = c.Departments.Select(c => c.Name).ToList(),
                       CategoryName = c.CompanyCategories.Select(cc => cc.Category.Name).ToList()

                   })
                    .FirstOrDefaultAsync();


                if (company == null)
                {
                    return NotFound();
                }

                return Ok(company);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return BadRequest("Error saving in database, try again later please...");

            }
        }
    }
}
