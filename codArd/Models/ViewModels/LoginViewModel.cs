using System.ComponentModel.DataAnnotations;

namespace codArd.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Введи Email")]
        [EmailAddress(ErrorMessage = "Неправильний Email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Введи пароль")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }
    }
}
