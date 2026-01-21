using System.Security.Claims;

namespace Authentication.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserId(this ClaimsPrincipal user)
        {
            return user.FindFirstValue(ClaimTypes.NameIdentifier) ??
                throw new Exception("User Id claim not found");
        }
    }
}
