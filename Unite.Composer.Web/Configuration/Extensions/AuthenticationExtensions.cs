using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Unite.Composer.Web.Configuration.Options;
using Unite.Composer.Web.Mcp;

namespace Unite.Composer.Web.Configuration.Extensions;

public static class AuthenticationExtensions
{
    public static void AddJwtAuthenticationOptions(this AuthenticationOptions options)
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }

    public static void AddJwtBearerOptions(this JwtBearerOptions options)
    {
        var apiOptions = new ApiOptions();

        options.RequireHttpsMetadata = false;
        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(apiOptions.Key),
            ValidateIssuerSigningKey = true,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    }

    public static void AddMcpJwtBearerOptions(this JwtBearerOptions options)
    {
        var (issuer, resource) = McpExtensions.GetResource();
        var metadata = new Uri(issuer, McpExtensions.MetadataPath).AbsoluteUri;
        var key = HMACSHA256.HashData(new ApiOptions().Key, "unite-mcp-signing"u8);
        var scope = McpExtensions.Scope;

        options.MapInboundClaims = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuerSigningKey = true,
            ValidateIssuer = true,
            ValidIssuer = issuer.AbsoluteUri,
            ValidateAudience = true,
            ValidAudience = resource,
            IgnoreTrailingSlashWhenValidatingAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidTypes = ["at+jwt"]
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                var error = context.AuthenticateFailure == null ? "" : ", error=\"invalid_token\"";
                context.Response.Headers.WWWAuthenticate = $"Bearer resource_metadata=\"{metadata}\", scope=\"{scope}\"{error}";

                return Task.CompletedTask;
            },
            OnForbidden = context =>
            {
                context.Response.Headers.WWWAuthenticate = $"Bearer error=\"insufficient_scope\", resource_metadata=\"{metadata}\", scope=\"{scope}\"";
                return Task.CompletedTask;
            }
        };
    }
}
