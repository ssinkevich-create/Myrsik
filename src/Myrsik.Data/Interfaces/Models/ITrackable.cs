using Myrsik.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Data.Interfaces
{
    public interface ITrackable
    {
        Guid EditedById { get; set; }
        User EditedBy { get; set; }
    }
}
