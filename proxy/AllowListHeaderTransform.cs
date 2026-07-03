using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

// This class removes all request headers we don't need
public class AllowListHeaderTransform : ITransformProvider
{
    //ADD LOGGER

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
            HttpRequestMessage proxyRequest = tranContext.ProxyRequest; // Request we build and send to the backend

            foreach (var header in tranContext.HttpContext.Request.Headers)
            {
                if (!allowedHeaders.Contains(header.Key)) continue;

                if (proxyRequest.Content != null && header.Key.StartsWith("Content-")) //ASP.NET content headers are not with the other headers
                {
                    proxyRequest.Content.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
                } else
                {
                    proxyRequest.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
                }
            }

            Dictionary<string, string?[]> requestHeaders = tranContext.HttpContext.Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToArray());
            string[] validHeaders = allowedHeaders.ToArray();

            return default;
        });

        // TODO Logs valid and request headers
    }

    public void ValidateCluster(TransformClusterValidationContext context) { }
    public void ValidateRoute(TransformRouteValidationContext context) { }
}