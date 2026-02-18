using Myrsik.Data.Models;
using System;
using System.Collections.Generic;

namespace Myrsik.Extensions
{
    public static class DateTimeExtesions
    {
        public static string ToStringFormat(this DateTime date, string format = "dd.MM.yyyy")
        {
            return date.ToString(format);
        }

        public static DateTime AddInterval(this DateTime date, PeriodPrice period)
        {
            switch (period.PeriodType)
            {
                case PeriodType.Day:
                    return date.AddDays(period.Period);
                case PeriodType.Week:
                    return date.AddDays(period.Period * 7);
                case PeriodType.Month:
                    return date.AddMonths(period.Period);
            }

            return date;
        }

        public static IEnumerable<DateTime> RangeTo(this DateTime from, DateTime to, Func<DateTime, DateTime> step = null)
        {
            if (step == null)
            {
                step = x => x.AddDays(1);
            }

            while (from <= to)
            {
                yield return from;
                from = step(from);
            }
        }

        public static IEnumerable<DateTime> RangeFrom(this DateTime to, DateTime from, Func<DateTime, DateTime> step = null)
        {
            return from.RangeTo(to, step);
        }
    }
}
