using System;
using System.Collections.Generic;

using Myrsik.Data.Interfaces;

namespace Myrsik.Data.Models
{
    public class Role : IEntityBase
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public virtual List<UserRoles> UserRoles { get; set; }
    }
}
