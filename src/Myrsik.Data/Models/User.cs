using System;
using System.Collections.Generic;

using Myrsik.Data.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Myrsik.Data.Models
{
    public class User : IEntityBase
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Login { get; set; }

        [Required]
        [StringLength(250)]
        public string Password { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<UserRoles> UserRoles { get; set; }
    }

}
