using EasySoft.Core.AdvanceFileRecord;
using EasySoft.Core.ErrorLogTransceiver.Assists;
using EasySoft.Core.ErrorLogTransceiver.Consumers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Extensions;
using EasySoft.UtilityTools.Standard.Exceptions;

namespace EasySoft.Core.ErrorLogTransceiver.Extensions;

/// <summary>
/// HostApplicationBuilderExtensions
/// </summary>
public static class HostApplicationBuilderExtensions
{
    private const string IdentifierAddErrorLogTransceiverCore = "85fad15fba9a45d6a77cec63eb6554d8";

    private const string IdentifierAddErrorLogCollector = "6847598d500543ad90c679c43205eeca";

    private const string IdentifierAddErrorLogConsumer = "c3f6357c77ca4c92a2b4daed2fd26fab";

    /// <summary>
    /// 装配错误日志通道收集器
    /// </summary>
    /// <remarks>
    /// 同时发送和消费，使用场景较低，单端消费, 不应和单发送器和单消费器同时装配
    /// </remarks>
    /// <param name="builder">构建器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddErrorLogTransceiverCore(
        this IHostApplicationBuilder builder
    )
    {
        if (builder.HasRegistered(IdentifierAddErrorLogTransceiverCore))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddErrorLogTransceiverCore)}");

        StartupConfigMessageAssist.AddConfigCollection(
            ErrorLogTransceiverConfigureAssist.GetConfigArrowDescriptionList(builder.Configuration)
        );

        builder.Services.AddErrorLogTransceiverConfigureAssist(builder.Configuration);

        var useTransmissionConfigValue = ErrorLogTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (!useTransmissionConfigValue.Value)
        {
            return builder;
        }

        var transmissionWayConfigValue = ErrorLogTransceiverConfigureAssist.GetTransmissionWay(
            builder.Configuration
        );

        switch (transmissionWayConfigValue.Value)
        {
            case ErrorLogTransceiverConfigureAssist.MemoryQueueName:
                builder.Services.AddErrorLogMemoryQueueCore(builder.Configuration);
                break;

            case ErrorLogTransceiverConfigureAssist.RabbitMQName:
                builder.Services.AddErrorLogRabbitMQCore(builder.Configuration);
                break;

            default:
                builder.Services.AddErrorLogMemoryQueueCore(builder.Configuration);
                break;
        }

        return builder;
    }

    /// <summary>
    /// 仅装配错误日志通道发送者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddErrorLogCollector(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null
    )
    {
        if (builder.HasRegistered(IdentifierAddErrorLogCollector))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddErrorLogCollector)}");

        var useTransmissionConfigValue = ErrorLogTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = ErrorLogTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case ErrorLogTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddErrorLogMemoryQueueProducer(builder.Configuration);
                    break;

                case ErrorLogTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddErrorLogRabbitMQProducer(builder.Configuration);
                    break;

                default:
                    builder.Services.AddErrorLogMemoryQueueProducer(builder.Configuration);
                    break;
            }
        }

        builder.Services.AddErrorLogCollector(action);

        return builder;
    }

    /// <summary>
    /// 仅装配错误日志通道消费者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <param name="instances">消费者最大数</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddErrorLogConsumer<TErrorLogConsumer>(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null,
        int instances = 1
    ) where TErrorLogConsumer : BaseErrorLogConsumer
    {
        if (builder.HasRegistered(IdentifierAddErrorLogConsumer))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddErrorLogConsumer)}");

        var useTransmissionConfigValue = ErrorLogTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = ErrorLogTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case ErrorLogTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddErrorLogMemoryQueueConsumer<TErrorLogConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                case ErrorLogTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddErrorLogRabbitMQConsumer<TErrorLogConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                default:
                    builder.Services.AddErrorLogMemoryQueueConsumer<TErrorLogConsumer>(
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