using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

// This class removes all request headers we don't need
public class AllowListHeaderTransform : ITransformProvider
{
    private readonly ILogger<AllowListHeaderTransform> _logger;

    public AllowListHeaderTransform(ILogger<AllowListHeaderTransform> logger)
    {
        _logger = logger;
    }

    public void Apply(TransformBuilderContext context)
    {
        string? headers = null;

        if (context.Route.Metadata != null)
        {
            context.Route.Metadata.TryGetValue("AllowedHeaders", out headers);
        }

        HashSet<string> allowedHeaders = (headers == null) ? new HashSet<string>(StringComparer.OrdinalIgnoreCase) : new HashSet<string>(headers.Split(","), StringComparer.OrdinalIgnoreCase);

        context.CopyRequestHeaders = false;

        context.AddRequestTransform( tranContext =>
        {

            /*if (allowedHeaders.Count >= tranContext.HttpContext.Request.Headers.Count + tranContext.ProxyRequest.Content.Headers.Count)
            {
                // if the valid header are more or equal then the headers then okay otherwise log warning

            var HeaderLog = new
            {
                RequestHeaders = tranContext.HttpContext.Request.Headers.Select(h => h.Key),
                ValidHeaders = allowedHeaders.ToArray()
            };


             _logger.LogInWarning("YARP header transform: {@HeaderLog}", HeaderLog);
            }*/


            HttpRequestMessage proxyRequest = tranContext.ProxyRequest; // Request we build and send to the backend

            foreach (var header in tranContext.HttpContext.Request.Headers)
            {
                if (!allowedHeaders.Contains(header.Key)) continue;

                // TODO this needs to be content headers cuase this acctully dosnt do anything need to test.
                // TODO log the request in the backend to check
                if (proxyRequest.Content != null && header.Key.StartsWith("Content-")) //ASP.NET content headers are not with the other headers
                {
                    proxyRequest.Content.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
                } else
                {
                    proxyRequest.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
                }
            }

            return default;
        });
    }

    public void ValidateCluster(TransformClusterValidationContext context) { }
    public void ValidateRoute(TransformRouteValidationContext context) { }
}