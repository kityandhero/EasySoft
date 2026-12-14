using EasySoft.Core.AdvanceNLog.Abstractions.Assists;
using EasySoft.Core.AdvanceNLog.Abstractions.ExtensionMethods;

namespace EasySoft.Core.AdvanceNLog.AspNetCore.ExtensionMethods;

public static class ServerCollectionExtensions
{
    /// <summary>
    /// 注入日志服务
    /// </summary>
    /// <param name="services">服务集</param>
    /// <param name="configuration">配置集</param>
    /// <param name="whetherDevelop">是否开发环境</param>
    /// <returns>服务集</returns>
    public static IServiceCollection AddAdvanceNLogWeb(
        this IServiceCollection services,
        IConfiguration configuration,
        bool whetherDevelop = false
    )
    {
        services.AddSingleton(new LogConfigureAssist(configuration));

        // NLog: Setup NLog for Dependency injection
        // builder.Logging.ClearProviders();

        // 使用如下库实现，更换可能不会读取自定义配置
        // NLog.Extensions.Hosting
        // NLog.Web.AspNetCore

        services.AddLogging(b =>
            {
                b.DoExtraConfig(configuration, whetherDevelop);

                b.AddNLogWeb();
            }
        );

        return services;
    }
}