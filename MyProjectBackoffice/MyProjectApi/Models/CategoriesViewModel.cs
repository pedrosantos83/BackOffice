using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models
{
    public class CategoriesViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The subject cannot exceed 50 characters")]
        [RegularExpression("^[a-zA-ZáéíóúâêîôûãõçÁÉÍÓÚÂÊÎÔÛÃÕÇ0-9\\s.,]+$", ErrorMessage = "Invalid Format")]
        public string Name { get; set; } = null!;

        //model company
        [Required(ErrorMessage = "Please Enter the Subject")]
        public List<Guid> CompanyId { get; set; }

        //model company
        [Required(ErrorMessage = "Please, choose one item.")]
        public List<string> CompanyName { get; set; } = null!;

        public  List<Guid> CompanyCategory { get; set; }

    }
}

