using Microsoft.AspNetCore.Authorization;
using Unite.Composer.Web.Configuration.Constants;
using Unite.Composer.Web.Extensions;
using Unite.Composer.Web.Mcp;

namespace Unite.Composer.Web.Configuration.Extensions;

public static class AuthorizationExtensions
{
    private const string PermissionClaimType = "permission";

    public static void AddAuthorizationOptions(this AuthorizationOptions options)
    {
        options.AddPolicy(Policies.Data.Writer, policy => policy
            .RequireClaim(PermissionClaimType, Permissions.Data.Write)
        );

        options.AddPolicy(McpExtensions.Scheme, policy =>
        {
            policy.AddAuthenticationSchemes(McpExtensions.Scheme);
            policy.RequireAuthenticatedUser();
            policy.RequireClaim(PermissionClaimType, Permissions.Data.Read);
            policy.RequireAssertion(context =>
            {
                var userId = context.User.GetUserId();
                if (userId == null || userId <= 0)
                    return false;

                var scopes = context.User.FindAll("scope");
                return scopes.Any(claim => claim.Value.Split(' ').Contains(McpExtensions.Scope));
            });
        });
    }
}
