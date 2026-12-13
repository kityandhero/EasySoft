using EasySoft.UtilityTools.AspNetCore.Configures;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Collector;
using EasySoft.UtilityTools.Standard.Producers;

namespace EasySoft.Core.LogServer.Core.Extensions;

/// <summary>
/// HostExtensions
/// </summary>
public static class WebApplicationExtensions
{
    internal static WebApplication UseLogSendExperiment(
        this WebApplication application
    )
    {
        return application
            .UseErrorLogSendExperiment()
            .UseGeneralLogSendExperiment()
            .UseSqlLogSendExperiment();
    }

    /// <summary>
    /// 错误日志发送实验
    /// </summary>
    /// <param name="application"></param>
    /// <returns></returns>
    internal static WebApplication UseErrorLogSendExperiment(
        this WebApplication application
    )
    {
        var errorLogCollector = ServiceProviderAssist.Resolve<IErrorLogCollector>();

        if (errorLogCollector == null)
        {
            var logger = LoggerAssist.GetLogger();

            logger.LogWarning("ErrorLog collector not exist!");

            return application;
        }

        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(UseErrorLogSendExperiment)}."
        );

        WebApplicationConfigure.OnApplicationStart += async (serviceProvider) =>
        {
            await DoErrorLogSendExperiment(serviceProvider);
        };

        return application;
    }

    /// <summary>
    /// 一般日志发送实验
    /// </summary>
    /// <param name="application"></param>
    /// <returns></returns>
    internal static WebApplication UseGeneralLogSendExperiment(
        this WebApplication application
    )
    {
        if (!GeneralConfigAssist.GetRemoteGeneralLogSwitch())
        {
            return application;
        }

        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(UseGeneralLogSendExperiment)}."
        );

        WebApplicationConfigure.OnApplicationStart += async (serviceProvider) =>
        {
            await DoGeneralLogSendExperiment(serviceProvider);
        };

        return application;
    }

    /// <summary>
    /// Sql日志发送实验
    /// </summary>
    /// <param name="application"></param>
    /// <returns></returns>
    internal static WebApplication UseSqlLogSendExperiment(
        this WebApplication application
    )
    {
        if (!SqlLogSwitchAssist.GetCurrentSwitch())
        {
            return application;
        }

        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(UseSqlLogSendExperiment)}."
        );

        WebApplicationConfigure.OnApplicationStart += async (serviceProvider) =>
        {
            await DoSqlLogSendExperiment(serviceProvider);
        };

        return application;
    }

    private static async Task DoErrorLogSendExperiment(IServiceProvider serviceProvider)
    {
        var environment = serviceProvider.GetService<IWebHostEnvironment>();

        var isDevelopment = environment.IsDevelopment();

        var errorLogExchange = new ErrorLogTransitiveMessage
        {
            Ignore = Whether.Yes.ToInt()
        };

        if (isDevelopment)
        {
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<object>();

            logger.LogAdvancePrompt(
                "Execute errorLog send experiment start."
            );

            logger.LogAdvancePrompt(
                "Experiment ErrorLog -> \"Ignore\":\"1\"."
            );
        }

        await serviceProvider.GetRequiredService<IErrorLogProducer>()
            .SendAsync(
                errorLogExchange
            );

        if (isDevelopment)
        {
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<object>();

            logger.LogAdvancePrompt(
                "Execute errorLog send experiment end."
            );
        }
    }

    private static async Task DoGeneralLogSendExperiment(IServiceProvider serviceProvider)
    {
        var environment = serviceProvider.GetService<IWebHostEnvironment>();

        var isDevelopment = environment.IsDevelopment();

        var generalLogMessage = new GeneralLogTransitiveMessage
        {
            Ignore = Whether.Yes.ToInt()
        };

        if (isDevelopment)
        {
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<object>();

            logger.LogAdvancePrompt(
                "Execute generalLog send experiment start."
            );

            logger.LogAdvancePrompt(
                "Experiment GeneralLog -> \"Ignore\":\"1\"."
            );
        }

        await serviceProvider.GetRequiredService<IGeneralLogProducer>()
            .SendAsync(
                generalLogMessage
            );

        if (isDevelopment)
        {
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<object>();

            logger.LogAdvancePrompt(
                "Execute generalLog send experiment end."
            );
        }
    }

    private static async Task DoSqlLogSendExperiment(IServiceProvider serviceProvider)
    {
        var environment = serviceProvider.GetService<IWebHostEnvironment>();

        var isDevelopment = environment.IsDevelopment();

        var exchange = new SqlLogTransitiveMessage
        {
            Ignore = Whether.Yes.ToInt()
        };

        if (isDevelopment)
        {
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<object>();

            logger.LogAdvancePrompt(
                "Execute sqlLog send experiment start."
            );

            logger.LogAdvancePrompt(
                "Experiment SqlLog -> \"Ignore\":\"1\"."
            );
        }

        await serviceProvider.GetRequiredService<ISqlLogProducer>()
            .SendAsync(
                exchange
            );

        if (isDevelopment)
        {
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<object>();

            logger.LogAdvancePrompt(
                "Execute sqlLog send experiment end."
            );
        }
    }
}