using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Common
{
    public class ApiResponse<T>
    {
        public string Message { get; set; }

        public int ErrorCode { get; set; }

        public T Data { get; set; }
    }

    public struct ApiStatusCode
    {
        public const int OK = 0;
        public const int FileUploadError = 10;
        public const int ValidationError = 20;

        public const int ServerError = 500;
    }
}
