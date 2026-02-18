using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Data.Interfaces
{
    public interface ILogService
    {
        /// <summary>
        /// Make log for an error.
        /// </summary>
        /// <param name="exception"></param>
        void Error(Exception exception);

        /// <summary>
        /// Make log for an error.
        /// </summary>
        /// <param name="exception"></param>
        /// <param name="message"></param>
        void Error(Exception exception, string message);

        /// <summary>
        /// Make log for an warning.
        /// </summary>
        /// <param name="message"></param>
        void Warning(string message);

        /// <summary>
        /// Make log with info type.
        /// </summary>
        /// <param name="message"></param>
        void Info(string message);

        /// <summary>
        /// Make log with debug type.
        /// </summary>
        /// <param name="message"></param>
        void Debug(string message);
    }
}
