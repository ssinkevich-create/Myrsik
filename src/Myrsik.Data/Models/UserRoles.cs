using System;

using Myrsik.Data.Interfaces;

namespace Myrsik.Data.Models
{
    public class UserRoles : IEntityBase
    {
        public Guid Id { get; set; }
        public virtual Role Role { get; set; }

        public Guid UserId { get; set; }
        public virtual User User { get; set; }

    }
}
