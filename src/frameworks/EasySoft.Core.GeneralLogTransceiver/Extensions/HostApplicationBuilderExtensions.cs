using EasySoft.Core.AdvanceFileRecord;
using EasySoft.Core.GeneralLogTransceiver.Assists;
using EasySoft.Core.GeneralLogTransceiver.Consumers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Extensions;
using EasySoft.UtilityTools.Standard.Exceptions;

namespace EasySoft.Core.GeneralLogTransceiver.Extensions;

/// <summary>
/// HostApplicationBuilderExtensions
/// </summary>
public static class HostApplicationBuilderExtensions
{
    private const string IdentifierAddGeneralLogTransceiverCore = "86f5bba438a741158aab45f6dfa5f3b5";

    private const string IdentifierAddGeneralLogCollector = "661de5f68186420881735a7764a92b8f";

    private const string IdentifierAddGeneralLogConsumer = "9d235199fbe84fe9afbfa30b609c1f5d";

    /// <summary>
    /// 装配一般日志通道收发器
    /// </summary>
    /// <remarks>
    /// 同时发送和消费，使用场景较低，单端消费, 不应和单发送器和单消费器同时装配
    /// </remarks>
    /// <param name="builder">构建器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddGeneralLogTransceiverCore(
        this IHostApplicationBuilder builder
    )
    {
        if (builder.HasRegistered(IdentifierAddGeneralLogTransceiverCore))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddGeneralLogTransceiverCore)}");

        StartupConfigMessageAssist.AddConfigCollection(
            GeneralLogTransceiverConfigureAssist.GetConfigArrowDescriptionList(builder.Configuration)
        );

        builder.Services.AddGeneralLogTransceiverConfigureAssist(builder.Configuration);

        var useTransmissionConfigValue = GeneralLogTransceiverConfigureAssist.GetUseTransmission(builder.Configuration);

        if (!useTransmissionConfigValue.Value)
        {
            return builder;
        }

        var transmissionWayConfigValue = GeneralLogTransceiverConfigureAssist.GetTransmissionWay(
            builder.Configuration
        );

        switch (transmissionWayConfigValue.Value)
        {
            case GeneralLogTransceiverConfigureAssist.MemoryQueueName:
                builder.Services.AddGeneralLogMemoryQueueCore(builder.Configuration);
                break;

            case GeneralLogTransceiverConfigureAssist.RabbitMQName:
                builder.Services.AddGeneralLogRabbitMQCore(builder.Configuration);
                break;

            default:
                builder.Services.AddGeneralLogMemoryQueueCore(builder.Configuration);
                break;
        }

        return builder;
    }

    /// <summary>
    /// 仅装配一般日志通道发送者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddGeneralLogCollector(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null
    )
    {
        if (builder.HasRegistered(IdentifierAddGeneralLogCollector))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddGeneralLogCollector)}");

        var useTransmissionConfigValue = GeneralLogTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = GeneralLogTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case GeneralLogTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddGeneralLogMemoryQueueProducer(builder.Configuration);
                    break;

                case GeneralLogTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddGeneralLogRabbitMQProducer(builder.Configuration);
                    break;

                default:
                    builder.Services.AddGeneralLogMemoryQueueProducer(builder.Configuration);
                    break;
            }
        }

        builder.Services.AddGeneralLogCollector(action);

        return builder;
    }

    /// <summary>
    /// 仅装配一般日志通道消费者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <param name="instances">消费者最大数</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddGeneralLogConsumer<TGeneralLogConsumer>(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null,
        int instances = 1
    ) where TGeneralLogConsumer : BaseGeneralLogConsumer
    {
        if (builder.HasRegistered(IdentifierAddGeneralLogConsumer))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddGeneralLogConsumer)}");

        var useTransmissionConfigValue = GeneralLogTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = GeneralLogTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case GeneralLogTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddGeneralLogMemoryQueueConsumer<TGeneralLogConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                case GeneralLogTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddGeneralLogRabbitMQConsumer<TGeneralLogConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                default:
                    builder.Services.AddGeneralLogMemoryQueueConsumer<TGeneralLogConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;
            }
        }
        else
        {
            throw new ConfigErrorException(
                useTransmissionConfigValue.ToErrorDescription("开启消费者需要设置为true")
            );
        }

        return builder;
    }
}