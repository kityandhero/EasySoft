using EasySoft.UtilityTools.AspNetCore.Results.Implements;
using EasySoft.UtilityTools.AspNetCore.Results.Interfaces;

namespace EasySoft.Core.Swagger.Transformers;

/// <summary>
/// ApiResultSchemaTransformer
/// </summary>
public class ApiResultSchemaTransformer : IOpenApiSchemaTransformer
{
    /// <summary>
    /// TransformAsync
    /// </summary>
    /// <param name="schema"></param>
    /// <param name="context"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken
    )
    {
        var jsonTypeInfo = context.JsonTypeInfo;

        if (jsonTypeInfo == null)
        {
            return Task.CompletedTask;
        }

        var modelType = jsonTypeInfo.Type;

        // 匹配 ApiResult / IApiResult
        if (modelType == typeof(ApiResult) || modelType == typeof(IApiResult))
        {
            schema.Description = "统一返回结果";
        }

        // ApiResult<T> / IApiResult<T>
        if (modelType.IsGenericType)
        {
            var genericDef = modelType.GetGenericTypeDefinition();
            if (genericDef == typeof(ApiResult<>) || genericDef == typeof(IApiResult<>))
            {
                schema.Description = "带数据的统一返回结果";
            }

            if (genericDef == typeof(ApiResult<,>) || genericDef == typeof(IApiResult<,>))
            {
                schema.Description = "双泛型统一返回结果";
            }
        }

        return Task.CompletedTask;
    }
}