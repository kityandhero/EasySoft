using EasySoft.Core.AuthenticationCore.Assists;
using EasySoft.Core.EasyToken.AccessControl;
using EasySoft.UtilityTools.AspNetCore.Extensions;
using EasySoft.UtilityTools.AspNetCore.Results.Implements;
using EasySoft.Core.AuthenticationCore.Attributes;
using EasySoft.Core.AuthenticationCore.ExtensionMethods;
using EasySoft.Core.AuthenticationCore.Operators;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Collector;
using EasySoft.UtilityTools.Standard.Enums;
using EasySoft.UtilityTools.Standard.Extensions;

namespace EasySoft.Core.EasyToken.Middlewares;

public class EasyTokenMiddleware : IMiddleware
{
    private readonly ILoggerFactory _loggerFactory;
    private readonly IWebHostEnvironment _hostEnvironment;

    public EasyTokenMiddleware(ILoggerFactory loggerFactory, IWebHostEnvironment environment)
    {
        _loggerFactory = loggerFactory;
        _hostEnvironment = environment;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var logger = _loggerFactory.CreateLogger<EasyTokenMiddleware>();

        logger.LogMiddlewareInvokeAsyncBefore<EasyTokenMiddleware>(_hostEnvironment);

        var operatorAttribute = context.TryGetMetadata<OperatorAttribute>();

        if (operatorAttribute == null)
        {
            await next.Invoke(context);

            return;
        }

        logger.LogMiddlewareInvokeAsyncAfter<EasyTokenMiddleware>(_hostEnvironment);

        var authenticationConfigureAssist = ServiceProviderAssist.Resolve<AuthenticationConfigureAssist>();

        var tokenNameConfigValue = authenticationConfigureAssist.GetTokenName();

        var token = context.GetToken(tokenNameConfigValue.Value);

        if (string.IsNullOrWhiteSpace(token))
        {
            await context.Response.WriteObjectAsJsonAsync(
                new ApiResult(
                    ReturnCode.TokenExpired.ToInt(),
                    false,
                    "无操作凭证或凭证已过期"
                ).ToExpandoObject()
            );

            return;
        }

        ServiceProviderAssist.Resolve<ITokenSecretOptions>();

        var tokenSecret = ServiceProviderAssist.Resolve<ITokenSecret>();

        try
        {
            string identity;
            bool expired;

            try
            {
                identity = tokenSecret.DecryptWithExpirationTime(token, out expired);
            }
            catch (Exception e)
            {
                var errorLogCollector = ServiceProviderAssist.Resolve<IErrorLogCollector>();

                if (errorLogCollector != null)
                {
                    ServiceProviderAssist.Resolve<IErrorLogCollector>()
                        .Publish(
                            e,
                            0,
                            context.BuildRequestInfo()
                        );
                }
                else
                {
                    logger.LogWarning("ErrorLog collector not exist!");
                }

                await context.Response.WriteObjectAsJsonAsync(
                    new ApiResult(
                        ReturnCode.TokenExpired.ToInt(),
                        false,
                        "凭证不适配解析规则"
                    ).ToExpandoObject()
                );

                return;
            }

            if (expired)
            {
                await context.Response.WriteObjectAsJsonAsync(
                    new ApiResult(
                        ReturnCode.TokenExpired.ToInt(),
                        false,
                        "无操作凭证或凭证已过期"
                    ).ToExpandoObject()
                );

                return;
            }

            var actualOperator = ServiceProviderAssist.Resolve<IActualOperator>();

            actualOperator.SetToken(token);

            actualOperator.SetIdentity(identity);

            if (!actualOperator.IsAnonymous())
            {
                await next.Invoke(context);
            }
            else
            {
                await context.Response.WriteObjectAsJsonAsync(
                    new ApiResult(
                        ReturnCode.TokenExpired.ToInt(),
                        false,
                        "无操作凭证或凭证已过期"
                    ).ToExpandoObject()
                );
            }
        }
        catch (Exception e)
        {
            var errorLogCollector = ServiceProviderAssist.Resolve<IErrorLogCollector>();

            if (errorLogCollector != null)
            {
                ServiceProviderAssist.Resolve<IErrorLogCollector>()
                    .Publish(
                        e,
                        0,
                        context.BuildRequestInfo()
                    );
            }
            else
            {
                logger.LogWarning("ErrorLog collector not exist!");
            }

            await context.Response.WriteObjectAsJsonAsync(
                new ApiResult(
                    ReturnCode.TokenExpired.ToInt(),
                    false,
                    HostEnvironmentAssist.GetEnvironment().IsDevelopment() ? e.Message : "校验凭证时发生错误",
                    HostEnvironmentAssist.GetEnvironment().IsDevelopment()
                        ? new
                        {
                            stackTrace = e.StackTrace
                        }
                        : null
                ).ToExpandoObject()
            );
        }
    }
}