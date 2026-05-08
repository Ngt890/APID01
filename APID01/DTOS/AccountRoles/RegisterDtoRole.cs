using System.ComponentModel.DataAnnotations;

namespace APID01.DTOS.AccountRoles
{
    public class RegisterDtoRole

    {

        public string UserName { get; set; }
        public string Password { get; set; }
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
        public string Address { get; set; }

    }
}
