using EasySoft.Core.PrepareStartWork.PrepareWorks;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Extensions;

namespace EasySoft.Core.PrepareStartWork.ExtensionMethods;

public static class HostExtensions
{
    /// <summary>
    /// UsePrepareStartWork
    /// </summary>
    /// <param name="application"></param>
    /// <returns></returns>
    public static IHost UsePrepareStartWork(
        this IHost application
    )
    {
        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(UsePrepareStartWork)}."
        );

        #region PrepareCovertStartWork

        if (!application.Services.IsRegistered<IPrepareCovertStartWork>())
        {
            StartupDescriptionMessageAssist.AddPrompt(
                "PrepareCovertStartWork not exist, ignore."
            );

            return application;
        }

        var prepareCovertStartWork = application.Services.GetRequiredService<IPrepareCovertStartWork>();

        if (prepareCovertStartWork == null)
        {
            StartupDescriptionMessageAssist.AddPrompt(
                "PrepareCovertStartWork is null, ignore."
            );

            return application;
        }

        prepareCovertStartWork.DoWork();

        StartupDescriptionMessageAssist.AddPrompt(
            "PrepareCovertStartWork do work complete."
        );

        #endregion

        #region PrepareStartWork

        if (!application.Services.IsRegistered<IPrepareStartWork>())
        {
            StartupDescriptionMessageAssist.AddPrompt(
                "PrepareStartWork not exist, ignore."
            );

            return application;
        }

        var prepareStartWork = application.Services.GetRequiredService<IPrepareStartWork>();

        if (prepareStartWork == null)
        {
            StartupDescriptionMessageAssist.AddPrompt(
                "PrepareStartWork is null, ignore."
            );

            return application;
        }

        prepareStartWork.DoWork();

        StartupDescriptionMessageAssist.AddPrompt(
            "PrepareStartWork do work complete."
        );

        #endregion

        return application;
    }
}