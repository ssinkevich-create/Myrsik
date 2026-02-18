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
    public class BasePeriodPrice : IEntityBase
    {
        public Guid Id { get; set; }
        
        public int Period { get; set; }
        public PeriodType PeriodType { get; set; } = PeriodType.Week;
        public int Price { get; set; }

        public DateTime CreatedDate { get; set; }

        [JsonIgnore]
        [NotMapped]
        public string AvPrice
        {
            get
            {
                var value = (double)Price / (double)Period;
                return Math.Round(value, 1).ToString("0.00", new CultureInfo("en"));
            }
        }

        [NotMapped]
        public String FullName
        {
            get
            {
                return String.Format("{0} / {1}pуб", Title, Price);
            }
        }

        [JsonIgnore]
        [NotMapped]
        public String Title
        {
            get
            {
                return String.Format("{0} {1}", Period, NormalizeTitle(Period));
            }
        }

        [JsonIgnore]
        [NotMapped]
        public String NormalizedTitle
        {
            get
            {
                return NormalizeTitle(Period);
            }
        }

        [JsonIgnore]
        [NotMapped]
        public String DefaultTitle
        {
            get
            {
                return NormalizeTitle(1);
            }
        }

        public String NormalizeTitle(int period)
        {
            if (this.PeriodType == PeriodType.Day)
            {
                switch (period)
                {
                    case 1:
                        return "день";
                    case 2:
                    case 3:
                    case 4:
                        return "дня";
                    default:
                        return "дней";
                }
            }
            else if (this.PeriodType == PeriodType.Week)
            {
                switch (period)
                {
                    case 1:
                        return "неделя";
                    case 2:
                    case 3:
                    case 4:
                        return "недели";
                    default:
                        return "недель";
                }

            }
            else if (this.PeriodType == PeriodType.Month)
            {
                switch (period)
                {
                    case 1:
                        return "месяц";
                    case 2:
                    case 3:
                    case 4:
                        return "месяца";
                    default:
                        return "месяцев";
                }

            }
            else if (this.PeriodType == PeriodType.Hour)
            {
                switch (period)
                {
                    case 1:
                        return "час";
                    case 2:
                    case 3:
                    case 4:
                        return "часа";
                    default:
                        return "часов";
                }

            }

            return this.PeriodType.ToString().ToLower();
        }
    }

    public enum PeriodType : int
    {
        [Display(Name = "День")]
        Day,
        [Display(Name = "Неделя")]
        Week,
        [Display(Name = "Месяц")]
        Month,
        [Display(Name = "Год")]
        Year,
        [Display(Name = "Час")]
        Hour
    }
}
