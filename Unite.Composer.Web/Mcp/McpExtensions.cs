using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol;
using ModelContextProtocol.AspNetCore;
using Unite.Composer.Web.Configuration.Constants;

namespace Unite.Composer.Web.Mcp;

public static class McpExtensions
{
    internal const string Scheme = "Mcp";
    internal const string Scope = Permissions.Data.Read;
    internal const string MetadataPath = "/.well-known/oauth-protected-resource/mcp";
    private const string McpPath = "/mcp";

    public static void AddSearchMcp(this WebApplicationBuilder builder)
    {
        var serializerOptions = new JsonSerializerOptions(McpJsonUtilities.DefaultOptions)
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        };

        builder.Services.AddMcpServer()
            .WithHttpTransport(options => options.SessionMode = HttpServerSessionMode.Stateless)
            .AddAuthorizationFilters()
            .WithToolsFromAssembly(typeof(McpExtensions).Assembly, serializerOptions);
    }

    public static void MapSearchMcp(this WebApplication app)
    {
        var (issuer, resource) = GetResource();

        object Metadata() => new
        {
            resource,
            authorization_servers = new[] { issuer.AbsoluteUri },
            scopes_supported = new[] { Scope },
            bearer_methods_supported = new[] { "header" }
        };

        var allowedOrigin = issuer.GetLeftPart(UriPartial.Authority);

        app.UseWhen(context => context.Request.Path == McpPath, branch =>
        {
            branch.Use(async (context, next) =>
            {
                context.Response.Headers.CacheControl = "no-store";
                var origins = context.Request.Headers.Origin;
                var matchesAllowedOrigin = origins.Count == 1 &&
                    string.Equals(origins[0], allowedOrigin, StringComparison.OrdinalIgnoreCase);

                if (origins.Count > 0 && !matchesAllowedOrigin)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return;
                }

                await next(context);
            });
        });

        app.MapGet(MetadataPath, Metadata);
        app.MapGet("/.well-known/oauth-protected-resource", Metadata);
        app.MapMcp(McpPath).RequireAuthorization(Scheme);
    }


    internal static (Uri Issuer, string Resource) GetResource()
    {
        var host = Environment.GetEnvironmentVariable("UNITE_INSTANCE_HOST") ?? "https://localhost";
        var instance = new Uri(host);
        var issuer = new UriBuilder(Uri.UriSchemeHttps, instance.Host, instance.IsDefaultPort ? -1 : instance.Port).Uri;
        return (issuer, new Uri(issuer, McpPath).AbsoluteUri);
    }
}
