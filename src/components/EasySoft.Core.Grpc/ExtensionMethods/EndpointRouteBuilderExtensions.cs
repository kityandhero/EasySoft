using EasySoft.UtilityTools.Core.Assists;
using Microsoft.AspNetCore.Routing;

namespace EasySoft.Core.Grpc.ExtensionMethods;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapAdvanceGrpcService<TService>(
        this IEndpointRouteBuilder builder
    ) where TService : class
    {
        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(MapAdvanceGrpcService)}<{typeof(TService).Name}>."
        );

        builder.MapGrpcService<TService>();

        return builder;
    }
}