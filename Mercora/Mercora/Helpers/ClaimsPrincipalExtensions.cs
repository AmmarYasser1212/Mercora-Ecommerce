using System.Security.Claims;

namespace Mercora.Helpers
{
    static class ClaimsPrincipalExtensions
    {
        public static Guid GetBusinessUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirst("business_user_id")?.Value;

            if (string.IsNullOrEmpty(value))
                throw new Exception("business_user_id claim not found");

            return Guid.Parse(value);
        }
    }
}
