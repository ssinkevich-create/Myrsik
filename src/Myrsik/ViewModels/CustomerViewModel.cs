using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class CustomerViewModel: BaseViewModel
    {
        [Required]
        [StringLength(50)]
        public String FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public String LastName { get; set; }

        [Required]
        [StringLength(50)]
        public String MiddleName { get; set; }

        [Required]
        [StringLength(12)]
        public String Phone { get; set; }

        [Required]
        [StringLength(12)]
        public String SecondaryPhone { get; set; }

        [Required]
        [StringLength(10)]
        public String PassportNo { get; set; }

        [Required]
        [StringLength(14)]
        public String PersonalNumber { get; set; }

        public DateTime PassportIssueDate { get; set; } = DateTime.Now.Date;

        public DateTime? PassportExpireDate { get; set; }

        [Required]
        [StringLength(256)]
        public String PassportIssuedBy { get; set; }

        [Required]
        [StringLength(256)]
        public String Address { get; set; }

        public String FullName
        {
            get { return string.Format("{0} {1} {2}", LastName, FirstName, MiddleName); }
        }
    }
}
