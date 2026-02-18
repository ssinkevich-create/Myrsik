using Microsoft.AspNetCore.Http;
using Myrsik.Data.Interfaces;
using Myrsik.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Myrsik.Services
{
    public class IdentificationService: IIdentificationService
    {
        private readonly ILogService _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IdentificationService(ILogService logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetUserId()
        {
            try
            {
                if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                {
                    return _httpContextAccessor.HttpContext.User.GetUserId();
                }

                return Guid.Empty;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ex.Message);
                throw;
            }
        }
    }
}
