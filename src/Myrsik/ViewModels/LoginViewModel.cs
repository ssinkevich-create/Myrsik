using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please, enter login")]
        public string Login { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Please, enter password")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
