using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Myrsik.Data.Interfaces;
using EntityFrameworkCore.Triggers;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Myrsik.Data.Models
{
    public class Order: IEntityBase, ITrackable
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid EditedById { get; set; }

        public int ShortId { get; set; }
        
        public virtual Customer Customer { get; set; }
        public String Comment { get; set; }
        public OrderStatus Status { get; set; }

        [StringLength(20)]
        public String Color { get; set; }

        public virtual DateTime CreatedDate { get; set; } 
        public virtual DateTime UpdatedDate { get; set; }
        public virtual User EditedBy { get; set; }
        
        public virtual List<OrderDetails> Items { get; set; }
        public virtual List<OrderComment> Comments { get; set; }

        [NotMapped]
        public bool IsCompleted { get { return !Items.Any(x => !x.EndDate.HasValue); } }

        static Order()
        {
            Triggers<Order>.Inserting += entry =>
            {
                entry.Entity.CreatedDate = entry.Entity.UpdatedDate = DateTime.Now;

                var db = entry.Context as Myrsik.Data.Context.DataContext;
                entry.Entity.ShortId = db.Orders
                    .Select(o => (int?)o.ShortId)  // <-- Приводим к nullable
                    .Max() ?? 0 + 1;
            };
            Triggers<Order>.Updating += (entry) =>
            {
                //var context = entry.Context;
                //var before = entry.Original;

                //var entity = context.ChangeTracker.Entries<Order>().Where(t => t.Entity.Id == entry.Entity.Id).First();
                //var items = context.ChangeTracker.Entries<OrderDetails>().Select(x => x.OriginalValues.ToObject() as OrderDetails).ToList();

                //var original = entity.OriginalValues.ToObject() as Order;
                //original.Items = entry.Entity.Items.ToList();
                //original.Items.RemoveAll(pr => items.Any(p => !p.OrderId.HasValue && p.Id == pr.Id));
                //original.Items.AddRange(items.Where(p => p.OrderId.HasValue && p.OrderId.Value == original.Id).Where(x => !original.Intervals.Any(p => p.Id == x.Id)));

                //context.Add(new OrderHistory(original));

                entry.Entity.UpdatedDate = DateTime.Now;
            };
        }
    }

    public enum OrderStatus : int
    {
        Active = 1,
        Closed = 2
    }
}
