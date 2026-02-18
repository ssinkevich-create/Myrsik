using System;
using System.Linq;
using System.Security.Claims;

namespace Myrsik.Extensions
{
    public static class ClaimsExtensions
    {
        public static string GetUserFullName(this ClaimsPrincipal claims)
        {
            var userGivenName = claims.Claims.Where(x => x.Type == ClaimTypes.GivenName).SingleOrDefault();
            if (userGivenName != null)
                return claims.Claims.Where(x => x.Type == ClaimTypes.GivenName).SingleOrDefault().Value;
            return null;

        }
        public static Guid GetUserId(this ClaimsPrincipal claims)
        {
            var id = claims.Claims.Where(x => x.Type == ClaimTypes.Sid).SingleOrDefault();
            Guid userId = new Guid();
            if (id != null)
            {
                Guid.TryParse(id.Value, out userId);
            }

            return userId;

        }

        public static bool IsAdmin(this ClaimsPrincipal claims)
        {
            if (claims.IsInRole("Admin"))
                return true;

            return false;
        }
        public static bool IsManager(this ClaimsPrincipal claims)
        {
            if (claims.IsInRole("Manager"))
                return true;

            return false;
        }
    }


}
