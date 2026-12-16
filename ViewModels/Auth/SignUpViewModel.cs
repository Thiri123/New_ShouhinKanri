using System.ComponentModel.DataAnnotations;

namespace New_ShouhinKanri.ViewModels.Auth
{
    public class SignUpViewModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
