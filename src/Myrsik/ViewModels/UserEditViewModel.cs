using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class UserEditViewModel: BaseViewModel
    {
        [Required(ErrorMessage = "Please, enter name")]
        [StringLength(50, ErrorMessage = "User login must be more than 5 characters", MinimumLength = 5)]
        public string Login { get; set; }

        [Required(ErrorMessage = "Please, select role for user")]
        public ICollection<Guid> RolesId { get; set; }

        public bool IsActive { get; set; }
    }
}
