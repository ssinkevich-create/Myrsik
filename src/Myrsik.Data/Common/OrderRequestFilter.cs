using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Data.Common
{
    public class OrderRequestFilter : RequestFilter
    {
        public bool HideClosedItems { get; set; } = true;
    }
}
