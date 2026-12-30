using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ProcurementAssistant.Models.AccountControllerModels
{
    // The username and password sent from the frontend for logging in, yet to be verified
    public class LoginModel
    {
        [Required(ErrorMessage = "Username is required.")]
        public string? Username { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string? Password { get; set; }
    }

}
