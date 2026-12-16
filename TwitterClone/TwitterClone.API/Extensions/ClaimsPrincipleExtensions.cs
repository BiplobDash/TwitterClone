using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TwitterClone.API.Extensions
{
    public static class ClaimsPrincipleExtensions
    {
        public static Guid GetUserById(this ClaimsPrincipal user)
        {
            var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.Parse(sub!);
        }
    }
}
