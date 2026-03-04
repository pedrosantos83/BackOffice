using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models
{
    public class SmtpSettingsViewModel

    {
        [Required(ErrorMessage = "please fill out this field")]
        public string smtpServer { get; set; }
        [Required(ErrorMessage = "please fill out this field")]
        [Range(1, 65535, ErrorMessage = "please fill out this field")]
        public int smtpPort {  get; set; }
       
        public bool enableSsl {  get; set; }
        [Required(ErrorMessage = "please fill out this field")]
        public string senderName { get; set; }

        //[DataType(DataType.Password)]
        //[Display(Name = "Password")]
        [Required(ErrorMessage = "please fill out this field")]
        public string senderPassword { get; set; }
        [Required(ErrorMessage = "please fill out this field")]
        [EmailAddress(ErrorMessage = "please enter a valid email format")]
        public string senderEmail { get; set; } = null!;
        //[Required]
        [EmailAddress(ErrorMessage = "please enter a valid email format")]
        public string lastReceiver { get; set; } = null!;

        [StringLength(6, ErrorMessage = "Token cannot exceed 6 characters")]
        [Required(ErrorMessage = "please fill out this field")]
        
        public string? Token { get; set; }

        public bool? IsActive { get; set; } 
    }

}

