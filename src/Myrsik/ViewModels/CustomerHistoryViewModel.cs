using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class CustomerHistoryViewModel 
    {
        public Guid CustomerId { get; set; }

        [Required]
        [StringLength(50)]
        public String FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public String LastName { get; set; }

        [Required]
        [StringLength(50)]
        public String MiddleName { get; set; }

        public String FullName
        {
            get { return string.Format("{0} {1} {2}", LastName, FirstName, MiddleName); }
        }

        public List<Order> Orders { get; set; }
    }
}
