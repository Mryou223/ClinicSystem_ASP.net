using ClinicDM.Helpers;
using System.ComponentModel.DataAnnotations;

namespace ClinicDM.ViewModels
{
    public class UserCreateVM
    {
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public String Email { get; set; }

        [DataType(DataType.Password)]
        public String Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public String ConfirmPassword { get; set; }

        [EnumDataType(typeof(AppRoles), ErrorMessage = "Invalid role.")]
        public String Role { get; set; }

        [Display(Name = "Profile Picture")]
        public IFormFile? ProfilePicture { get; set; }
    }
}
