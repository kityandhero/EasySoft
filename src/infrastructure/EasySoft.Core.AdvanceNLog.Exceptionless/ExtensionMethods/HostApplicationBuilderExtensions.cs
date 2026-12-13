using EasySoft.Core.AdvanceNLog.Exceptionless.Assists;
using EasySoft.UtilityTools.AspNetCore.Configures;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Startup;
using Microsoft.Extensions.Hosting;

namespace EasySoft.Core.AdvanceNLog.Exceptionless.ExtensionMethods;

public static class HostApplicationBuilderExtensions
{
    public static IHostApplicationBuilder AddAdvanceExceptionless(this IHostApplicationBuilder builder)
    {
        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(AddAdvanceExceptionless)}."
        );

        builder.Services.AddExceptionlessConfigureAssist(builder.Configuration);

        var exceptionlessTeleportConfigValue = ExceptionlessConfigureAssist.GetExceptionlessTeleport(
            builder.Configuration
        );

        StartupConfigMessageAssist.AddConfig(
            exceptionlessTeleportConfigValue.ToArrowDescription()
        );

        if (!exceptionlessTeleportConfigValue.Value)
        {
            return builder;
        }

        if (Assists.FlagAssist.GetAdvanceExceptionlessInitializeWhetherCompleted())
        {
            return builder;
        }

        builder.Services.AddAdvanceExceptionless(builder.Configuration);

        WebApplicationConfigure.AddWebApplicationExtraAction(
            new ExtraAction<WebApplication>().SetName("").SetAction(application => application.UseExceptionless())
        );

        Assists.FlagAssist.SetAdvanceExceptionlessInitializeCompleted();

        StartupDescriptionMessageAssist.AddPrompt(
            $"Exceptionless is in use, address is {ExceptionlessConfigureAssist.GetExceptionlessServerUrl(builder.Configuration)}."
        ); 

        return builder;
    }
}