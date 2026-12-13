using EasySoft.Core.AccessWayTransceiver.Assists;
using EasySoft.Core.AccessWayTransceiver.Consumers;
using EasySoft.Core.AdvanceFileRecord;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Exceptions;
using EasySoft.UtilityTools.Core.Extensions;

namespace EasySoft.Core.AccessWayTransceiver.Extensions;

/// <summary>
/// HostApplicationBuilderExtensions
/// </summary>
public static class HostApplicationBuilderExtensions
{
    private const string IdentifierAddAccessWayTransceiverCore = "4ec18ad1548347c2a5f0cc73526c332d";

    private const string IdentifierAddAccessWayCollector = "e556428cbe0048d1a6f379b8bb2d9942";

    private const string IdentifierAddAccessWayConsumer = "167fe5bb859b47e8b4183cffa3d16afb";

    /// <summary>
    /// 装配 AccessWay 通道收发器
    /// </summary>
    /// <remarks>
    /// 同时发送和消费，使用场景较低，单端消费, 不应和单发送器和单消费器同时装配
    /// </remarks>
    /// <param name="builder">构建器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddAccessWayTransceiverCore(
        this IHostApplicationBuilder builder
    )
    {
        if (builder.HasRegistered(IdentifierAddAccessWayTransceiverCore))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddAccessWayTransceiverCore)}");

        StartupConfigMessageAssist.AddConfigCollection(
            AccessWayTransceiverConfigureAssist.GetConfigArrowDescriptionList(builder.Configuration)
        );

        builder.Services.AddAccessWayTransceiverConfigureAssist(builder.Configuration);

        var useTransmissionConfigValue = AccessWayTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (!useTransmissionConfigValue.Value)
        {
            return builder;
        }

        var transmissionWayConfigValue = AccessWayTransceiverConfigureAssist.GetTransmissionWay(
            builder.Configuration
        );

        switch (transmissionWayConfigValue.Value)
        {
            case AccessWayTransceiverConfigureAssist.MemoryQueueName:
                builder.Services.AddAccessWayMemoryQueueCore(builder.Configuration);
                break;

            case AccessWayTransceiverConfigureAssist.RabbitMQName:
                builder.Services.AddAccessWayRabbitMQCore(builder.Configuration);
                break;

            default:
                builder.Services.AddAccessWayMemoryQueueCore(builder.Configuration);
                break;
        }

        return builder;
    }

    /// <summary>
    /// 仅装配 AccessWay 通道发送者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddAccessWayCollector(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null
    )
    {
        if (builder.HasRegistered(IdentifierAddAccessWayCollector))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddAccessWayCollector)}");

        var useTransmissionConfigValue = AccessWayTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = AccessWayTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case AccessWayTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddAccessWayMemoryQueueProducer(builder.Configuration);
                    break;

                case AccessWayTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddAccessWayRabbitMQProducer(builder.Configuration);
                    break;

                default:
                    builder.Services.AddAccessWayMemoryQueueProducer(builder.Configuration);
                    break;
            }
        }

        builder.Services.AddAccessWayCollector(action);

        return builder;
    }

    /// <summary>
    /// 仅装配 AccessWay 通道消费者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <param name="instances">消费者最大数</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddAccessWayConsumer<TAccessWayConsumer>(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null,
        int instances = 1
    ) where TAccessWayConsumer : BaseAccessWayConsumer
    {
        if (builder.HasRegistered(IdentifierAddAccessWayConsumer))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddAccessWayConsumer)}");

        var useTransmissionConfigValue = AccessWayTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = AccessWayTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case AccessWayTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddAccessWayMemoryQueueConsumer<TAccessWayConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                case AccessWayTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddAccessWayRabbitMQConsumer<TAccessWayConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                default:
                    builder.Services.AddAccessWayMemoryQueueConsumer<TAccessWayConsumer>(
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