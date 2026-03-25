using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos.Category;
using System.Runtime.CompilerServices;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;


namespace MyProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {

        private readonly ComplaintsContext _context;
        public CategoriesController(ComplaintsContext context)
        {
            _context = context;
        }
        [HttpGet]
        //public IActionResult Index()
        //{
        //    try
        //    {
        //        var data = _context.Categories
        //            .Include(c => c.CompanyCategories)
        //                .ThenInclude(cc => cc.Company)
        //            .ToList();

        //        var viewModel = data.Select(c => new GetCategories { 
        //            Id=c.Id,
        //            Name = c.Name,
        //            CompanyName = c.CompanyCategories
        //            .Select(c=>c.Company.Name).ToList()
        //            }).ToList();

        //        return Ok(viewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex);
        //        return StatusCode(500, "Internal server error");

        //    }
        //}
        public async Task <ActionResult<PagedResult<GetCategories>>> Index([FromQuery] PaginationParams parameters)
        {
            try
            {
                var data = await _context.Categories.OrderBy(i => i.Name)
                    .Include(c => c.CompanyCategories)
                        .ThenInclude(cc => cc.Company)
                    .ToListAsync();

                var viewModel = data.Select(c => new GetCategories { 
                    Id=c.Id,
                    Name = c.Name,
                    CompanyName = c.CompanyCategories
                    .Select(c=>c.Company.Name).ToList()
                    }).ToList();

                return Ok(viewModel);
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
        [HttpPost]
        public async Task<ActionResult> CreateCategories(CreateCategoriesDto category)
        {
            try
            {
                
                var exists = await _context.Categories
                     .AnyAsync(d => d.Name.ToLower() == category.Name.ToLower());

                if (exists)
                    return Conflict("Existed category");
                //criar category
                var catego = new Category
                {
                        Id = category.Id,
                        Name = category.Name
                };
                

                _context.Categories.Add(catego);


                //criar categoryCompanies
                foreach (var cat in category.CompaniesId)
                {
                    var detest = new CompanyCategory
                    {
                        Id = Guid.NewGuid(),
                        CategoryId = category.Id,
                        CompanyId = cat
                    };

                    _context.CompanyCategories.Add(detest);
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
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategoryId(Guid id)
        {
            try

            {
                var category = await _context.Categories.FindAsync(id);
                if (category == null)
                {
                    return NotFound();
                }
                return Ok(category);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, "Internal server error");

            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Category>> EditCategories(Guid Id, [FromBody] Category category)
        {
            try
            {
                var exists = await _context.Categories
                   .AnyAsync(d => d.Name.ToLower() == category.Name.ToLower());

                if (exists)
                    return Conflict("Existed category");

                var cat = await _context.Categories.FindAsync(Id);

                //cat.Id = cat.Id;
                cat.Name = category.Name;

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
