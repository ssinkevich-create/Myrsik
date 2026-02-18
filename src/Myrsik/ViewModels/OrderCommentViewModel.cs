using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class OrderCommentViewModel : BaseViewModel
    {
        [Required()]
        [StringLength(250, MinimumLength = 2)]
        public string Comment { get; set; }
        
        public String Created { get; set; }

        public Guid OrderId { get; set; }

        public String Author { get; set; }
    }
}
