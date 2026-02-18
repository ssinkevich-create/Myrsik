using EntityFrameworkCore.Triggers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Data.Models
{
    public class OrderProductPrice: BasePeriodPrice
    {
        public Guid OrderDetailsId { get; set; }

        static OrderProductPrice()
        {
            Triggers<OrderProductPrice>.Inserting += entry => entry.Entity.CreatedDate = DateTime.Now;
        }
    }
}
