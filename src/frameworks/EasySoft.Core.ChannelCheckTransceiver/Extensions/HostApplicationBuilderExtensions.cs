using EasySoft.Core.AdvanceFileRecord;
using EasySoft.Core.ChannelCheckTransceiver.Assists;
using EasySoft.Core.ChannelCheckTransceiver.Consumers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Extensions;
using EasySoft.UtilityTools.Standard.Exceptions;

namespace EasySoft.Core.ChannelCheckTransceiver.Extensions;

/// <summary>
/// HostApplicationBuilderExtensions
/// </summary>
public static class HostApplicationBuilderExtensions
{
    private const string IdentifierAddChannelCheckTransceiverCore = "da590e2881a64a4396314e5e172ea531";

    private const string IdentifierAddChannelCheckCollector = "e16831eb1bdc4a38b8b8f44a6f28729d";

    private const string IdentifierAddChannelCheckConsumer = "20d08b3ac982449d87fe2607c9b4955b";

    /// <summary>
    /// 装配通道检测通道收发器
    /// </summary>
    /// <remarks>
    /// 同时发送和消费，使用场景较低，单端消费, 不应和单发送器和单消费器同时装配
    /// </remarks>
    /// <param name="builder">构建器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddChannelCheckTransceiverCore(
        this IHostApplicationBuilder builder
    )
    {
        if (builder.HasRegistered(IdentifierAddChannelCheckTransceiverCore))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddChannelCheckTransceiverCore)}");

        StartupConfigMessageAssist.AddConfigCollection(
            ChannelCheckTransceiverConfigureAssist.GetConfigArrowDescriptionList(builder.Configuration)
        );

        builder.Services.AddChannelCheckTransceiverConfigureAssist(builder.Configuration);

        var useTransmissionConfigValue = ChannelCheckTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (!useTransmissionConfigValue.Value)
        {
            return builder;
        }

        var transmissionWayConfigValue = ChannelCheckTransceiverConfigureAssist.GetTransmissionWay(
            builder.Configuration
        );

        switch (transmissionWayConfigValue.Value)
        {
            case ChannelCheckTransceiverConfigureAssist.MemoryQueueName:
                builder.Services.AddChannelCheckMemoryQueueCore(builder.Configuration);
                break;

            case ChannelCheckTransceiverConfigureAssist.RabbitMQName:
                builder.Services.AddChannelCheckRabbitMQCore(builder.Configuration);
                break;

            default:
                builder.Services.AddChannelCheckMemoryQueueCore(builder.Configuration);
                break;
        }

        return builder;
    }

    /// <summary>
    /// 仅装配通道检测通道发送者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddChannelCheckCollector(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null
    )
    {
        if (builder.HasRegistered(IdentifierAddChannelCheckCollector))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddChannelCheckCollector)}");

        var useTransmissionConfigValue = ChannelCheckTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = ChannelCheckTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case ChannelCheckTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddChannelCheckMemoryQueueProducer(builder.Configuration);
                    break;

                case ChannelCheckTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddChannelCheckRabbitMQProducer(builder.Configuration);
                    break;

                default:
                    builder.Services.AddChannelCheckMemoryQueueProducer(builder.Configuration);
                    break;
            }
        }

        builder.Services.AddChannelCheckCollector(action);

        return builder;
    }

    /// <summary>
    /// 仅装配通道检测通道消费者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <param name="instances">消费者最大数</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddChannelCheckConsumer<TChannelCheckConsumer>(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null,
        int instances = 1
    ) where TChannelCheckConsumer : BaseChannelCheckConsumer
    {
        if (builder.HasRegistered(IdentifierAddChannelCheckConsumer))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddChannelCheckConsumer)}");

        var useTransmissionConfigValue = ChannelCheckTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = ChannelCheckTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case ChannelCheckTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddChannelCheckMemoryQueueConsumer<TChannelCheckConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                case ChannelCheckTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddChannelCheckRabbitMQConsumer<TChannelCheckConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                default:
                    builder.Services.AddChannelCheckMemoryQueueConsumer<TChannelCheckConsumer>(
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