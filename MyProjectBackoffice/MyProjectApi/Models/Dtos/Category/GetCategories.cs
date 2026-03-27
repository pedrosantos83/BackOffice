using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models.Dtos.Category
{
    public class GetCategories
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        //model company
        //public List<Guid> CompanyId { get; set; }

        //model company
        public List<string> CompanyName { get; set; } = null!;

        //public List<Guid> CompanyCategory { get; set; }

    }
}

