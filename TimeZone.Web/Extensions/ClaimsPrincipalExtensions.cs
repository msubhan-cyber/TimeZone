using System.Security.Claims;

namespace TimeZone.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("User is not logged in.");
    }

    public static bool IsAdmin(this ClaimsPrincipal user)
        => user.IsInRole(Domain.Constants.RoleNames.Admin);
}