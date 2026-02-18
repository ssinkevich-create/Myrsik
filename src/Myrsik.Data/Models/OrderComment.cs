using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Myrsik.Data.Interfaces;
using EntityFrameworkCore.Triggers;
using System.ComponentModel.DataAnnotations.Schema;

namespace Myrsik.Data.Models
{
    public class OrderComment : IEntityBase
    {
        public OrderComment()
        {
            
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid OrderId { get; set; }

        public virtual User User { get; set; }

        [Required]
        [StringLength(500)]
        public String Comment { get; set; }

        [NotMapped]
        public String Author { get { if (User == null) return null; return User.Login; } }

        [NotMapped]
        public String Created { get { return CreatedDate.ToString("dd.MM.yyyy HH:mm:ss"); } }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }



        static OrderComment()
        {
            Triggers<OrderComment>.Inserting += entry => entry.Entity.CreatedDate = entry.Entity.UpdatedDate = DateTime.Now;
            Triggers<OrderComment>.Updating += entry => entry.Entity.UpdatedDate = DateTime.Now;
        }
    }
}
