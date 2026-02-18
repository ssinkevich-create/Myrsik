using Microsoft.AspNetCore.Mvc.Rendering;
using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class OrderViewModel : BaseViewModel
    {
        public Guid CustomerId { get; set; }

        public int ShortId { get; set; }

        public String CustomerName { get; set; }

        [StringLength(250)]
        public String Comment { get; set; }

        public List<OrderComment> Comments { get; set; }

        public List<OrderDetails> Items { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Active;

        public SelectList SelectedCustomer { get; set; }
    }
}
