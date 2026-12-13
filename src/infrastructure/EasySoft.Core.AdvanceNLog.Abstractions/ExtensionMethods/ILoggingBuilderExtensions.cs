using EasySoft.Core.AdvanceNLog.Abstractions.Renderers;
using EasySoft.Core.AdvanceNLog.Abstractions.Utils;
using EasySoft.UtilityTools.Core.Extensions;

namespace EasySoft.Core.AdvanceNLog.Abstractions.ExtensionMethods;

public static class ILoggingBuilderExtensions
{
    /// <summary>
    /// 日志配置
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="configuration">配置集</param>
    /// <param name="whetherDevelop">是否开发环境</param>
    /// <returns>服务集</returns>
    public static ILoggingBuilder DoExtraConfig(
        this ILoggingBuilder builder,
        IConfiguration configuration,
        bool whetherDevelop = false
    )
    {
        builder.ClearProviders();

        LogManager.Setup()
            .SetupExtensions(ext =>
                {
                    ext.RegisterLayoutRenderer<ShortLevelLayoutRenderer>("shortlevel");

                    ext.RegisterLayoutRenderer<AnsiHighlightLayoutRenderer>("ansi-highlight");
                }
            );

        var embedConfig = Tools.GetNlogEmbedConfig(
            configuration,
            whetherDevelop
        );

        LogManager.Configuration = new NLogLoggingConfiguration(
            new ConfigurationBuilder()
                .AddJsonContent(embedConfig)
                .Build()
                .GetSection("NLog")
        );

        return builder;
    }
}