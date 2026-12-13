using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.Exceptions;
using EasySoft.UtilityTools.Standard.Models;

namespace EasySoft.Core.Hosting.Scheduler.Kernel.Assists;

public class HostingSchedulerConfigureAssist
{
    #region Fields

    #region ConfigureNode

    /// <summary>
    /// HostingSchedulerConfigureNode
    /// </summary>
    public const string HostingSchedulerConfigureNode = "HostingScheduler";

    /// <summary>
    /// InstallPrefixConfigureNode
    /// </summary>
    public const string InstallPrefixConfigureNode = "InstallPrefix";

    #endregion

    #endregion

    #region Properties

    /// <summary>
    /// Configuration
    /// </summary>
    public IConfiguration Configuration { get; private set; }

    #endregion

    #region Methods

    #region GetInstallPrefix

    /// <summary>
    /// 获取要安装的调度应用的名称前缀
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<string> GetInstallPrefix(IConfiguration configuration)
    {
        var node = StringAssist.Join(
            [
                HostingSchedulerConfigureNode,
                InstallPrefixConfigureNode
            ],
            ":"
        );

        var v = (configuration[node] ?? "").Trim();

        var configValue = new ConfigValue<string>
        {
            Node = node,
            Value = string.IsNullOrWhiteSpace(v) ? "" : v,
            EffectiveValueDescription = ""
        };

        return configValue;
    }

    /// <summary>
    /// 获取要安装的调度应用的名称前缀
    /// </summary>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public ConfigValue<string> GetInstallPrefix()
    {
        return GetInstallPrefix(Configuration);
    }

    #endregion

    #endregion
}