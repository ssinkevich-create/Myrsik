using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class ProductHistoryViewModel 
    {
        public Guid ProductId { get; set; }

        [Required]
        [StringLength(50)]
        public String Name { get; set; }

        public List<Order> Orders { get; set; }
    }
}
