using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProjectAPI.Models;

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
        public IActionResult Index()
        {
            var test = _context.Categories.ToList();
            return Ok(test);
        }
    }
}
