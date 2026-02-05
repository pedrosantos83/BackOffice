using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MyProjectAPI.Models
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase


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
}
}
