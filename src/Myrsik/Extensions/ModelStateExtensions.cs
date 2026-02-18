using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Extensions
{
    public static class ModelStateExtensions
    {
        public static string Errors(this ModelStateDictionary state)
        {
            return string.Join("; ", state.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
        }
    }
}
