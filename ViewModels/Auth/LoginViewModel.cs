using System.ComponentModel.DataAnnotations;

namespace New_ShouhinKanri.ViewModels.Auth
{
    public class LoginViewModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
