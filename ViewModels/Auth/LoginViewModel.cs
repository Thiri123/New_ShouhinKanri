using System.ComponentModel.DataAnnotations;

namespace New_ShouhinKanri.ViewModels.Auth
{
    public class LoginViewModel
    {
        [Required]
        public string UserID { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
