using EasySoft.UtilityTools.AspNetCore.Extensions;
using EasySoft.UtilityTools.AspNetCore.Results.Implements;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.Collector;
using EasySoft.UtilityTools.Standard.Enums;
using EasySoft.UtilityTools.Standard.Exceptions;
using EasySoft.UtilityTools.Standard.Extensions;

namespace EasySoft.Core.Web.Framework.Kernel.Filters;

/// <summary>
/// GlobalExceptionFilter
/// </summary>
public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly IWebHostEnvironment _hostEnvironment;

    public GlobalExceptionFilter(IWebHostEnvironment hostEnvironment)
    {
        _hostEnvironment = hostEnvironment;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.ExceptionHandled)
        {
            return;
        }

        LoggerAssist.GetLogger()
            .LogError(
                0,
                context.Exception,
                "{Message}",
                context.Exception.Message
            );

        if (context.Exception.InnerException != null)
        {
            LoggerAssist.GetLogger()
                .LogError(
                    0,
                    context.Exception.InnerException,
                    "{Message}",
                    context.Exception.InnerException.Message
                );
        }

        if (context.Exception is TokenException)
        {
            var resultTokenExpired = new ApiResult(
                ReturnCode.TokenExpired.ToInt(),
                false,
                context.Exception.Message
            );

            context.Result = new JsonResult(
                resultTokenExpired,
                JsonConvertAssist.CreateJsonSerializerSettings()
            );

            context.ExceptionHandled = true;

            return;
        }

        var result = new ApiResult(
            ReturnCode.Error.ToInt(),
            false,
            "服务发生错误"
        );

        if (_hostEnvironment.IsDevelopment())
        {
            result.Message += ": " + context.Exception.Message;
            result.Data = context.Exception.StackTrace;
        }

        var errorLogCollector = ServiceProviderAssist.Resolve<IErrorLogCollector>();

        if (errorLogCollector != null)
        {
            var requestInfo = context.HttpContext.BuildRequestInfo();

            ServiceProviderAssist.Resolve<IErrorLogCollector>()
                .Publish(
                    context.Exception,
                    0,
                    requestInfo
                );
        }
        else
        {
            var logger = LoggerAssist.GetLogger();

            logger.LogWarning("ErrorLog collector not exist!");
        }

        context.Result = new JsonResult(
            result,
            JsonConvertAssist.CreateJsonSerializerSettings()
        );

        context.ExceptionHandled = true;
    }
}