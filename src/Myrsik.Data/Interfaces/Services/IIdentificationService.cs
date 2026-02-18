using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Data.Interfaces
{
    public interface IIdentificationService
    {
        /// <summary>
        /// Get identification of the current user.
        /// </summary>
        /// <returns></returns>
        Guid GetUserId();
    }
}
