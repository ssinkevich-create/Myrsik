using Myrsik.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using Myrsik.Extensions;

namespace Myrsik.Data.Models
{
    public class OrderDetails : IEntityBase
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid OrderId { get; set; }

        public virtual Product Product { get; set; }
        public virtual List<PeriodPrice> Intervals { get; set; }

        public virtual List<OrderProductPrice> ProductPrices { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }

        [JsonIgnore]
        [NotMapped]
        public DateTime ExpirationDate
        {
            get
            {
                var date = this.StartDate;
                foreach (var period in this.Intervals.OrderBy(x => x.CreatedDate))
                {
                    date = date.AddInterval(period);
                }

                return date;
            }
        }
    }
}
