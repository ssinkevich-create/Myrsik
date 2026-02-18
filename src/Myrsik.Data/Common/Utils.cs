using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Myrsik.Data.Common
{
    public static class Utils
    {
        public static string HashPassword(string password)
        {
            string hashedPassword = "";
            using (var sha256 = SHA256.Create())
            {
                hashedPassword = BitConverter.ToString(sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
            }
            return hashedPassword;
        }
    }
}
