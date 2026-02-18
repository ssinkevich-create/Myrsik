using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class UserViewModel: BaseViewModel
    {
        [Required(ErrorMessage = "Please, enter name")]
        [StringLength(50, ErrorMessage = "User login must be more than 5 characters", MinimumLength = 5)]
        public string UserLogin { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Please, enter password")]
        [StringLength(50, ErrorMessage = "Password must be more than 6 characters", MinimumLength = 6)]
        public string UserPassword { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Please, enter password")]
        [Compare("UserPassword", ErrorMessage = "Passwords are not equals")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Please, select role for user")]
        public ICollection<Guid> RolesId { get; set; }

        public bool IsActive { get; set; }
    }
}
