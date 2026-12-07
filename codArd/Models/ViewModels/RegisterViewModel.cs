using System.ComponentModel.DataAnnotations;

namespace codArd.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Введи Email")]
        [EmailAddress(ErrorMessage = "Неправильний Email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Введи пароль")]
        [MinLength(8, ErrorMessage = "Мінімум 8 символів")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Повтори пароль")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Паролі не збігаються")]
        public string ConfirmPassword { get; set; } = "";

        [Required(ErrorMessage = "Вибери роль")]
        public string Role { get; set; } = "Student";
    }
}
