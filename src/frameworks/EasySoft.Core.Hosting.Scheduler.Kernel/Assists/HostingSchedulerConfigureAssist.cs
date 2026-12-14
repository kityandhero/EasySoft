using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.Exceptions;
using EasySoft.UtilityTools.Standard.Models;

namespace EasySoft.Core.Hosting.Scheduler.Kernel.Assists;

/// <summary>
/// 驻留调度器配置辅助器
/// </summary>
public class HostingSchedulerConfigureAssist
{
    #region Fields

    #region ConfigureNode

    /// <summary>
    /// 驻留调度器配置jie'dian
    /// </summary>
    public const string HostingSchedulerConfigureNode = "HostingScheduler";

    /// <summary>
    /// 名称前缀配置节点，多个实例的情况下用于辨别
    /// </summary>
    public const string NamePrefixConfigureNode = "NamePrefix";

    /// <summary>
    /// 名称配置节点
    /// </summary>
    public const string NameConfigureNode = "Name";

    #endregion

    #endregion

    #region Properties

    /// <summary>
    /// Configuration
    /// </summary>
    public IConfiguration Configuration { get; private set; }

    #endregion

    #region Methods

    #region GetNamePrefix

    /// <summary>
    /// 获取要安装的调度应用的名称前缀
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<string> GetNamePrefix(IConfiguration configuration)
    {
        var node = StringAssist.Join(
            [
                HostingSchedulerConfigureNode,
                NamePrefixConfigureNode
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
    public ConfigValue<string> GetNamePrefix()
    {
        return GetNamePrefix(Configuration);
    }

    #endregion

    #region GetName

    /// <summary>
    /// 获取要安装的调度应用的名称
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<string> GetName(IConfiguration configuration)
    {
        var node = StringAssist.Join(
            [
                HostingSchedulerConfigureNode,
                NameConfigureNode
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
    /// 获取要安装的调度应用的名称
    /// </summary>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public ConfigValue<string> GetName()
    {
        return GetName(Configuration);
    }

    #endregion

    #endregion
}