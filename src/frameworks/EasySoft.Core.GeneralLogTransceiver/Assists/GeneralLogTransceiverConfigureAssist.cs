using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.Exceptions;
using EasySoft.UtilityTools.Standard.Extensions;
using EasySoft.UtilityTools.Standard.Models;

namespace EasySoft.Core.GeneralLogTransceiver.Assists;

/// <summary>
/// GeneralLogTransceiverConfigureAssist
/// </summary>
public class GeneralLogTransceiverConfigureAssist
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
    /// GeneralLogTransceiverConfigureNode
    /// </summary>
    public const string GeneralLogTransceiverConfigureNode = "GeneralLogTransceiver";

    /// <summary>
    /// GeneralLogMessageServiceKey
    /// </summary>
    public const string GeneralLogMessageTransceiver = "GeneralLogMessageTransceiver";

    /// <summary>
    /// GeneralLogMessageServiceKey
    /// </summary>
    public const string GeneralLogMessageServiceKey = "GeneralLogMessageTransceiver";

    /// <summary>
    /// GeneralLogMessageExchange
    /// </summary>
    public const string GeneralLogMessageExchange = "GeneralLogMessageExchange";

    /// <summary>
    /// GeneralLogMessageRoutingKey
    /// </summary>
    public const string GeneralLogMessageRoutingKey = "GeneralLogMessageRoutingKey";

    /// <summary>
    /// GeneralLogMessageQueue
    /// </summary>
    public const string GeneralLogMessageQueue = "GeneralLogMessageQueue";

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
    /// PrefixConfigureNode
    /// </summary>
    public const string PrefixConfigureNode = "Prefix";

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
    /// GeneralLogTransceiverConfigureAssist
    /// </summary>
    /// <param name="configuration"></param>
    public GeneralLogTransceiverConfigureAssist(IConfiguration configuration)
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
                GeneralLogTransceiverConfigureNode,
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
                GeneralLogTransceiverConfigureNode,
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
                GeneralLogTransceiverConfigureNode,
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
    /// 获取 GeneralLogTransceiver RabbitMQ 连接字符串
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<string> GetRabbitMQConnectionString(IConfiguration configuration)
    {
        var useTransmissionConfigValue = GetUseTransmission(configuration);

        var node = StringAssist.Join(
            [
                GeneralLogTransceiverConfigureNode,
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
    /// 获取 GeneralLogTransceiver RabbitMQ 连接字符串
    /// </summary>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public ConfigValue<string> GetRabbitMQConnectionString()
    {
        return GetRabbitMQConnectionString(Configuration);
    }

    #endregion

    #region GetPrefix

    /// <summary>
    /// 获取 GeneralLogTransceiver RabbitMQ 连接字符串
    /// </summary>
    /// <param name="configuration">配置集</param>
    /// <exception cref="ConfigErrorException">配置异常</exception>
    public static ConfigValue<string> GetPrefix(IConfiguration configuration)
    {
        var node = StringAssist.Join(
            [
                GeneralLogTransceiverConfigureNode,
                PrefixConfigureNode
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
    /// 获取 GeneralLogTransceiver RabbitMQ 连接字符串
    /// </summary>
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