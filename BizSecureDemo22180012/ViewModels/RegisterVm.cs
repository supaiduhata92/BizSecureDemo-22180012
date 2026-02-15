using System.ComponentModel.DataAnnotations;

namespace BizSecureDemo22180012.ViewModels
{
    public class RegisterVm
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

    }
}
