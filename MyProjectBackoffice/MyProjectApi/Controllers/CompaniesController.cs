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
            try
            {
                var test = _context.Companies.ToList();
                return Ok(test);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, please try again later..." });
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
                    return BadRequest("Existed category");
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
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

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
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, please try again later..." });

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
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error saving in database, try again later please..." });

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
                return RedirectToAction("Error", "Home", new { ErrorMessage = "Error loading data, please try again later..." });

            }
        }
    }
}
