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
        // Retrive the allowed headers from the route metadata
        string? headers = null;

        if (context.Route.Metadata != null)
        {
            context.Route.Metadata.TryGetValue("AllowedHeaders", out headers);
        }

        HashSet<string> allowedHeaders = (headers == null) ? new HashSet<string>(StringComparer.OrdinalIgnoreCase) : new HashSet<string>(headers.Split(","), StringComparer.OrdinalIgnoreCase);


        // Transform the request headers to only include the allowed headers
        context.CopyRequestHeaders = false;

        context.AddRequestTransform( tranContext =>
        {
            HttpRequestMessage proxyRequest = tranContext.ProxyRequest; // Request we build and send to the backend

            foreach (var header in tranContext.HttpContext.Request.Headers)
            {
                if (!allowedHeaders.Contains(header.Key)) continue;

                // In the proxy request content headers are stored in a different spot under content.
                if (proxyRequest.Content != null && header.Key.StartsWith("Content-"))
                {
                    proxyRequest.Content.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
                } else
                {
                    proxyRequest.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
                }
            }

            var Headers = new
            {
                allowedHeaders = allowedHeaders.ToArray(),
                originalHeaders = tranContext.HttpContext.Request.Headers.Select(h => h.Key)
            };

            _logger.LogInformation("Request stripped of extra headers {@Headers}", Headers);
            
            return default;
        });
    }

    public void ValidateCluster(TransformClusterValidationContext context) { }
    public void ValidateRoute(TransformRouteValidationContext context) { }
}