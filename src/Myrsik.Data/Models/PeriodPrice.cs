using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Myrsik.Data.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using System.Globalization;
using EntityFrameworkCore.Triggers;
using System.ComponentModel.DataAnnotations;

namespace Myrsik.Data.Models
{
    public class PeriodPrice : BasePeriodPrice
    {
        [JsonIgnore]
        public Guid? ProductId { get; set; }

        [JsonIgnore]
        public Guid? OrderDetailsId { get; set; }

        static PeriodPrice()
        {
            Triggers<PeriodPrice>.Inserting += entry => entry.Entity.CreatedDate = DateTime.Now;
        }
    }
}
