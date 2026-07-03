using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration)); // Logging provider

builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false; // Dosn't add server headers to response
    options.Limits.MaxRequestBodySize = 10 * 1024 * 1024;
    options.Limits.MaxRequestHeaderCount = 25;
    options.Limits.MaxRequestHeadersTotalSize = 16 * 1024;
});

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms<AllowListHeaderTransform>(); // Removes unused request headers (Logs valid and request headers)

var app = builder.Build();

//TODO authentication between api and proxy
//Ratelimiter

// TODO Rejet anything that content-type is not json log it
app.UseSerilogRequestLogging();
app.UseMiddleware<CheckContentTypeMiddleware>(); // Regect if content-type is not json
app.MapReverseProxy();

app.Run();
