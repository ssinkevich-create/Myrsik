using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Myrsik.Data.Models;

namespace Myrsik.Data.Interfaces
{
    public interface ICategoriesViewModel
    {
        List<Category> Categories { get; }
    }
}
