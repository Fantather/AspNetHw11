using System.ComponentModel.DataAnnotations;

namespace AspNetHw11.Models.Account.InputModels
{
    public class RegisterInputModel
    {
        [MinLength(2, ErrorMessage = "Слишком короткое имя")]
        public string UserName { get; set; }


        [EmailAddress(ErrorMessage = "Не корректный Email")]
        public string Email { get; set; }


        public string Password { get; set; }


        [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; }
    }
}
