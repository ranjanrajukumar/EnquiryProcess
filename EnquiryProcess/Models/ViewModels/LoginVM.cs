using System.ComponentModel.DataAnnotations;

namespace EnquiryProcess.Models.ViewModels
{
    public class LoginVM
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}