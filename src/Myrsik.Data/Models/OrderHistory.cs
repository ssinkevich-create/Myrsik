using Myrsik.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Myrsik.Data.Models
{
    public class OrderHistory : IEntityBase
    {
        public OrderHistory()
        { }

        public OrderHistory(Order order)
        {
            Id = Guid.NewGuid();
            OrderId = order.Id;
            CustomerId = order.CustomerId;
            Comment = order.Comment;
            Status = order.Status;

            CreatedDate = order.CreatedDate;
            UpdatedDate = order.UpdatedDate;
            EditedById = order.EditedById;

            ItemsJson = JsonConvert.SerializeObject(order.Items ?? new Object());
        }

        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid EditedById { get; set; }

        [Column("Items")]
        public String ItemsJson { get; set; }
        public String Comment { get; set; }
        public OrderStatus Status { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
