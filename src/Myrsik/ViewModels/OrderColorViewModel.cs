using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class OrderColorViewModel
    {
        public Guid OrderId { get; set; }

        [StringLength(20)]
        public String Color { get; set; }
    }
}
