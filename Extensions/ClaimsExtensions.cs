using System.Security.Claims;

namespace PersonalFinanceAPI.Extensions
{
    public static class ClaimsExtensions
    {
        public static long GetUserId(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null) throw new UnauthorizedAccessException();
            return long.Parse(claim.Value);
        }
    }
}
