using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;

namespace MyProjectAPI.Models
{
    public class CategoriesViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        //model company
        public List<Guid> CompanyId { get; set; }

        //model company
        public List<string> CompanyName { get; set; } = null!;

        public  List<Guid> CompanyCategory { get; set; }

    }
}

