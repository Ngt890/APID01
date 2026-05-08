using System.ComponentModel.DataAnnotations;

namespace APID01.DTOS.Account
{
    public class RegisterDTO
    {
        
        public string UserName { get; set; }
        public string Password { get; set; }
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
        public string Email { get; set; }
        public string Address { get; set; } = string.Empty;
    }
}
