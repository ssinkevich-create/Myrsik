using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Myrsik.Data.Interfaces;
using EntityFrameworkCore.Triggers;
using System.ComponentModel;

namespace Myrsik.Data.Models
{
    public class OrderRequest: IEntityBase
    {
        public OrderRequest()
        {
            Status = OrderRequestStatus.New;
        }

        public Guid Id { get; set; }
        public Guid ProductId { get; set; }

        public virtual Product Product { get; set; }

        [Required]
        [StringLength(50)]
        public String Name { get; set; }

        [Required]
        [StringLength(12)]
        public String Phone { get; set; }

        [StringLength(500)]
        public String Comment { get; set; }

        public DateTime CreatedDate { get; set; }

        public OrderRequestStatus Status { get; set; }

        static OrderRequest()
        {
            Triggers<OrderRequest>.Inserting += entry => entry.Entity.CreatedDate = DateTime.Now;
        }
    }

    public enum OrderRequestStatus : int
    {
        [Display(Name = "Новая")]
        New = 1,
        [Display(Name = "Подтверждена")]
        Confirmed = 2,
        [Display(Name = "Закрыта")]
        Closed = 3
    }
}
