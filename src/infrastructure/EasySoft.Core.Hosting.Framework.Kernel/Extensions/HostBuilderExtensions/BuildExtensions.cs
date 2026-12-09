using EasySoft.UtilityTools.Core.Assists;
using Microsoft.Extensions.Logging;

namespace EasySoft.Core.Hosting.Framework.Kernel.Extensions.HostBuilderExtensions;

public static class BuildExtensions
{
    public static IHost BuildHost(
        this IHostBuilder builder
    )
    {
        var host = builder.Build();

        #region SetProvider

        StartupDescriptionMessageAssist.AddPrompt(
            $"SetProvider after build application."
        );

        ServiceProviderAssist.SetProvider(host.Services);

        #endregion

        FlagAssist.SetApplicationRunPerformed();

        // LoggerFactoryAssist.SetLoggerFactory(app.Services.GetRequiredService<ILoggerFactory>());

        var loggerFactory = ServiceProviderAssist.GetProvider().GetRequiredService<ILoggerFactory>();

        var logger = loggerFactory.CreateLogger("common");

        LoggerAssist.SetLogger(logger);

        // StartupConfigMessageAssist.AddConfig(
        //     $"Environment is {EnvironmentAssist.GetEnvironment().EnvironmentName}."
        // );

        // StartupConfigMessageAssist.AddConfig(
        //     $"EnvironmentAlias is {EnvironmentAssist.GetEnvironmentAliasName()}."
        // );

        // StartupConfigMessageAssist.AddConfig(
        //     $"ContentRootPath is \"{EnvironmentAssist.GetEnvironment().ContentRootPath}\"."
        // );
        //
        // StartupDescriptionMessageAssist.AddPrompt(
        //     $"Application start completed{(!FlagAssist.StartupUrls.Any() ? "." : $" at {FlagAssist.StartupUrls.Join(" ")}.")}"
        // );

        #region Startup Info Print

        StartupBuilderExtraActionMessageAssist.Print();

        StartupApplicationExtraActionMessageAssist.Print();

        StartupMvcOptionExtraActionMessageAssist.Print();

        StartupEndPointExtraActionMessageAssist.Print();

        StartupConfigMessageAssist.Print();

        StartupDescriptionMessageAssist.Print();

        #endregion

        // ------------------------

        LoggerAssist.Hint(
            AuxiliaryConfigure.BuildHintMessage().ToArray()
        );

        #region Startup Warn Print

        StartupWarnMessageAssist.Print();

        #endregion

        // app.RegisterWorks();

        return host;
    }
}