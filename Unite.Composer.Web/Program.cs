using FluentValidation.AspNetCore;
using Unite.Composer.Web.Mcp;
using Unite.Composer.Web.Configuration.Extensions;


var builder = WebApplication.CreateBuilder(args);


builder.Logging.ClearProviders();

builder.Logging.AddConsole();


builder.Services.AddServices();
builder.Services.AddMemoryCache();

builder.Services.AddResponseCompression(options => options.AddCompressionOptions());

builder.Services.AddAuthentication(options => options.AddJwtAuthenticationOptions())
                .AddJwtBearer(options => options.AddJwtBearerOptions())
                .AddJwtBearer(McpExtensions.Scheme, options => options.AddMcpJwtBearerOptions());

builder.Services.AddAuthorization(options => options.AddAuthorizationOptions());

builder.Services.AddControllers(options => options.AddMvcOptions())
                .AddJsonOptions(options => options.AddJsonOptions());

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddHttpContextAccessor();
builder.AddSearchMcp();


var app = builder.Build();

app.UseRouting();
app.MapSearchMcp();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();


app.Run();
