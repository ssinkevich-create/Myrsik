using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Data.Interfaces
{
    public interface IViberService
    {
        void SendMessage(string message);
    }
}
