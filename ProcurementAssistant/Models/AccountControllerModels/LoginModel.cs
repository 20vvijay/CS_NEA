using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ProcurementAssistant.Models.AccountControllerModels
{
    
    public class LoginModel
    {
        [Required(ErrorMessage = "Username is required.")]
        public string? Username { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string? Password { get; set; }
    }

}
