using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.ViewModels
{
    public class BaseViewModel
    {
        public Guid Id { get; set; }

        [JsonIgnore]
        [ScaffoldColumn(false)]
        public bool IsNew { get { return Id == Guid.Empty; } }
    }
}
