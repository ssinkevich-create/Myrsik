using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Myrsik.Data.Interfaces;
using System.ComponentModel.DataAnnotations;
using EntityFrameworkCore.Triggers;

namespace Myrsik.Data.Models
{
    public class Customer: IEntityBase
    {
        public Guid Id { get; set; }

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
        public DateTime PassportIssueDate { get; set; }

        public DateTime? PassportExpireDate { get; set; }

        [Required]
        [StringLength(14)]
        public String PersonalNumber { get; set; }

        [Required]
        [StringLength(256)]
        public String PassportIssuedBy { get; set; }

        [Required]
        [StringLength(256)]
        public String Address { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        public virtual List<Order> Orders { get; set; }

        static Customer()
        {
            Triggers<Customer>.Inserting += entry => entry.Entity.CreatedDate = entry.Entity.UpdatedDate = DateTime.Now;
            Triggers<Customer>.Updating += (entry) =>
            {
                var context = entry.Context;
                entry.Entity.UpdatedDate = DateTime.Now;
            };
        }
    }
}
