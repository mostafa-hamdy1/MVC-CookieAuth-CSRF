using System.ComponentModel.DataAnnotations;

namespace MVC_Day02.ViewModels
{
    public class LoginViewModel
    {
        // Require a username before attempting authentication.
        [Required(ErrorMessage = "Username is required")]
        public string UserName { get; set; } = string.Empty;

        // Require a password before attempting authentication.
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // Allow the user to choose whether the authentication cookie persists.
        public bool RememberMe { get; set; }
    }
}
