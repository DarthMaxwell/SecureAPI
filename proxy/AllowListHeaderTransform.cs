using Yarp.ReverseProxy.Transforms.Builder;

// This class removes all request headers we don't need
public class AllowListHeaderTransform : ITransformProvider
{
    public void Apply(TransformBuilderContext context)
    {
        context.CopyRequestHeaders = false;
    }

    public void ValidateCluster(TransformClusterValidationContext context) { }
    public void ValidateRoute(TransformRouteValidationContext context) { }
}