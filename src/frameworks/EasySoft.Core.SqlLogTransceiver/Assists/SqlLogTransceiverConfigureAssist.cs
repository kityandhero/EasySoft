using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.Exceptions;
using EasySoft.UtilityTools.Standard.Extensions;
using EasySoft.UtilityTools.Standard.Models;

namespace EasySoft.Core.SqlLogTransceiver.Assists;

/// <summary>
/// SqlLogTransceiverConfigureAssist
/// </summary>
public class SqlLogTransceiverConfigureAssist
{
    #region Fields

    /// <summary>
    /// MemoryQueue
    /// </summary>
    internal const string MemoryQueueName = "MemoryQueue";

    /// <summary>
    /// RabbitMQ
    /// </summary>
    internal const string RabbitMQName = "RabbitMQ";

    private static readonly ICollection<string> AvailableNameCollection = new List<string>
    {
        MemoryQueueName,
        RabbitMQName
    };

    #region ConfigureNode

    /// <summary>
    /// SqlLogTransceiverConfigureNode
    /// </summary>
    public const string SqlLogTransceiverConfigureNode = "SqlLogTransceiver";

    /// <summary>
    /// SqlLogMessageServiceKey
    /// </summary>
    public const string SqlLogMessageTransceiver = "SqlLogMessageTransceiver";

    /// <summary>
    /// SqlLogMessageServiceKey
    /// </summary>
    public const string SqlLogMessageServiceKey = "SqlLogMessageTransceiver";

    /// <summary>
    /// SqlLogMessageExchange
    /// </summary>
    public const string SqlLogMessageExchange = "SqlLogMessageExchange";

    /// <summary>
    /// SqlLogMessageRoutingKey
    /// </summary>
    public const string SqlLogMessageRoutingKey = "SqlLogMessageRoutingKey";

    /// <summary>
    /// SqlLogMessageQueue
    /// </summary>
    public const string SqlLogMessageQueue = "SqlLogMessageQueue";

    /// <summary>
    /// UseTransmissionConfigureNode
    /// </summary>
    public const string UseTransmissionConfigureNode = "UseTransmission";

    /// <summary>
    /// TransmissionWayConfigureNode
    /// </summary>
    public const string TransmissionWayConfigureNode = "TransmissionWay";

    /// <summary>
    /// UseLocalRecordConfigureNode
    /// </summary>
    public const string UseLocalRecordConfigureNode = "UseLocalRecord";

    /// <summary>
    /// SqlLogPrefix
    /// </summary>
    public const string SqlLogPrefix = "Prefix";

    #endregion

    #endregion

    #region Properties

    /// <summary>
    /// Configuration
    /// </summary>
    public IConfiguration Configuration { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// SqlLogTransceiverConfigureAssist
    /// </summary>
    /// <param name="configuration"></param>
    public SqlLogTransceiverConfigureAssist(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    #endregion

    #region Methods

    #region GetUseLocalRecord

    /// <summary>
    /// 是否适用本地记录
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<bool> GetUseLocalRecord(IConfiguration configuration)
    {
        var node = StringAssist.Join(
            [
                SqlLogTransceiverConfigureNode,
                UseLocalRecordConfigureNode
            ],
            ":"
        );

        var v = configuration[node] ?? "false";

        var configValue = new ConfigValue<bool>
        {
            Node = node,
            Value = v == "true",
            EffectiveValueDescription = "true|false"
        };

        if (!v.In("true", "false"))
        {
            throw new ConfigErrorException(
                configValue.ToErrorDescription()
            );
        }

        return configValue;
    }

    /// <summary>
    /// 是否适用本地记录
    /// </summary>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public ConfigValue<bool> GetUseLocalRecord()
    {
        return GetUseLocalRecord(Configuration);
    }

    #endregion

    #region GetUseTransmission

    /// <summary>
    /// 是否适用传输
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<bool> GetUseTransmission(IConfiguration configuration)
    {
        var node = StringAssist.Join(
            [
                SqlLogTransceiverConfigureNode,
                UseTransmissionConfigureNode
            ],
            ":"
        );

        var v = configuration[node] ?? "false";

        var configValue = new ConfigValue<bool>
        {
            Node = node,
            Value = v == "true",
            EffectiveValueDescription = "true|false"
        };

        if (!v.In("true", "false"))
        {
            throw new ConfigErrorException(
                configValue.ToErrorDescription()
            );
        }

        return configValue;
    }

    /// <summary>
    /// 是否适用传输
    /// </summary>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public ConfigValue<bool> GetUseTransmission()
    {
        return GetUseTransmission(Configuration);
    }

    #endregion

    #region GetTransmissionWay

    /// <summary>
    /// 获取传输通道
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<string> GetTransmissionWay(IConfiguration configuration)
    {
        var node = StringAssist.Join(
            [
                SqlLogTransceiverConfigureNode,
                TransmissionWayConfigureNode
            ],
            ":"
        );

        var v = configuration[node] ?? MemoryQueueName;

        var configValue = new ConfigValue<string>
        {
            Node = node,
            Value = v,
            EffectiveValueDescription = AvailableNameCollection.Join("|")
        };

        if (!v.In(AvailableNameCollection))
        {
            throw new ConfigErrorException(
                configValue.ToErrorDescription()
            );
        }

        return configValue;
    }

    /// <summary>
    /// 获取传输通道
    /// </summary>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public ConfigValue<string> GetTransmissionWay()
    {
        return GetTransmissionWay(Configuration);
    }

    #endregion

    #region GetRabbitMQConnectionString

    /// <summary>
    /// 获取 SqlLogTransceiver RabbitMQ 连接字符串
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <returns></returns>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<string> GetRabbitMQConnectionString(IConfiguration configuration)
    {
        var useTransmissionConfigValue = GetUseTransmission(configuration);

        var node = StringAssist.Join(
            [
                SqlLogTransceiverConfigureNode,
                "RabbitMQ",
                "ConnectionString"
            ],
            ":"
        );

        var v = configuration[node] ?? "";

        var configValue = new ConfigValue<string>
        {
            Node = node,
            Value = v,
            EffectiveValueDescription = ""
        };

        if (useTransmissionConfigValue.Value && string.IsNullOrWhiteSpace(v))
        {
            throw new ConfigErrorException(
                configValue.ToErrorDescription()
            );
        }

        return configValue;
    }

    /// <summary>
    /// 获取 SqlLogTransceiver RabbitMQ 连接字符串
    /// </summary>
    /// <returns></returns>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public ConfigValue<string> GetRabbitMQConnectionString()
    {
        return GetRabbitMQConnectionString(Configuration);
    }

    #endregion

    #region GetPrefix

    /// <summary>
    /// 获取 SqlLogTransceiver RabbitMQ 连接字符串
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <returns></returns>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<string> GetPrefix(IConfiguration configuration)
    {
        var node = StringAssist.Join(
            [
                SqlLogTransceiverConfigureNode,
                SqlLogPrefix
            ],
            ":"
        );

        var v = configuration[node] ?? "";

        var configValue = new ConfigValue<string>
        {
            Node = node,
            Value = v,
            EffectiveValueDescription = ""
        };

        return configValue;
    }

    /// <summary>
    /// 获取 SqlLogTransceiver RabbitMQ 连接字符串
    /// </summary>
    /// <returns></returns>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public ConfigValue<string> GetPrefix()
    {
        return GetPrefix(Configuration);
    }

    #endregion

    #region GetConfigArrowDescriptionList

    /// <summary>
    /// 获取 ErrorLogTransceiver RabbitMQ 连接字符串
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static IList<string> GetConfigArrowDescriptionList(IConfiguration configuration)
    {
        var result = new List<string>
        {
            GetPrefix(configuration).ToArrowDescription(),
            GetUseLocalRecord(configuration).ToArrowDescription(),
            GetUseTransmission(configuration).ToArrowDescription()
        };

        var useTransmissionConfigValue = GetUseTransmission(configuration);

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = GetTransmissionWay(configuration);

            result.Add(transmissionWayConfigValue.ToArrowDescription());

            if (transmissionWayConfigValue.Value == RabbitMQName)
            {
                result.Add(GetRabbitMQConnectionString(configuration).ToArrowDescription());
            }
        }

        result.Add();

        return result;
    }

    #endregion

    #endregion
}