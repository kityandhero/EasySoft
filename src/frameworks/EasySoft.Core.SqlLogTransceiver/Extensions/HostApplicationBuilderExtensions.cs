using EasySoft.Core.AdvanceFileRecord;
using EasySoft.Core.SqlLogTransceiver.Assists;
using EasySoft.Core.SqlLogTransceiver.Consumers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Extensions;
using EasySoft.UtilityTools.Standard.Exceptions;

namespace EasySoft.Core.SqlLogTransceiver.Extensions;

/// <summary>
/// 
/// </summary>
public static class HostApplicationBuilderExtensions
{
    private const string IdentifierAddSqlLogTransceiverCore = "e90a347617d04e4ea2a875162d4b530d";

    private const string IdentifierAddSqlLogCollector = "94a9396a86c84abab1b51f2d8a234884";

    private const string IdentifierAddSqlLogConsumer = "1b215f2f8f2e42a0bab4118e441d72d0";

    /// <summary>
    /// 配置远程SQL日志传输
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <returns></returns>
    public static IHostApplicationBuilder AddSqlLogTransceiverCore(
        this IHostApplicationBuilder builder
    )
    {
        if (builder.HasRegistered(IdentifierAddSqlLogTransceiverCore))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddSqlLogTransceiverCore)}");

        StartupConfigMessageAssist.AddConfigCollection(
            SqlLogTransceiverConfigureAssist.GetConfigArrowDescriptionList(builder.Configuration)
        );

        builder.Services.AddSqlLogTransceiverConfigureAssist(builder.Configuration);

        var useTransmissionConfigValue = SqlLogTransceiverConfigureAssist.GetUseTransmission(builder.Configuration);

        if (!useTransmissionConfigValue.Value)
        {
            return builder;
        }

        var transmissionWayConfigValue = SqlLogTransceiverConfigureAssist.GetTransmissionWay(
            builder.Configuration
        );

        switch (transmissionWayConfigValue.Value)
        {
            case SqlLogTransceiverConfigureAssist.MemoryQueueName:
                builder.Services.AddSqlLogMemoryQueueCore(builder.Configuration);
                break;

            case SqlLogTransceiverConfigureAssist.RabbitMQName:
                builder.Services.AddSqlLogRabbitMQCore(builder.Configuration);
                break;

            default:
                builder.Services.AddSqlLogMemoryQueueCore(builder.Configuration);
                break;
        }

        return builder;
    }

    /// <summary>
    /// 仅装配SQL日志通道发送者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddSqlLogCollector(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null
    )
    {
        if (builder.HasRegistered(IdentifierAddSqlLogCollector))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddSqlLogCollector)}");

        var useTransmissionConfigValue = SqlLogTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = SqlLogTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case SqlLogTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddSqlLogMemoryQueueProducer(builder.Configuration);
                    break;

                case SqlLogTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddSqlLogRabbitMQProducer(builder.Configuration);
                    break;

                default:
                    builder.Services.AddSqlLogMemoryQueueProducer(builder.Configuration);
                    break;
            }
        }

        builder.Services.AddSqlLogCollector(action);

        return builder;
    }

    /// <summary>
    /// 仅装配SQL日志通道消费者
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <param name="action">选项配置器</param>
    /// <param name="instances">消费者最大数</param>
    /// <returns>构建器</returns>
    public static IHostApplicationBuilder AddSqlLogConsumer<TSqlLogConsumer>(
        this IHostApplicationBuilder builder,
        Action<DateRollingUtf8FileRecorderOptions> action = null,
        int instances = 1
    ) where TSqlLogConsumer : BaseSqlLogConsumer
    {
        if (builder.HasRegistered(IdentifierAddSqlLogConsumer))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute($"{nameof(AddSqlLogConsumer)}");

        var useTransmissionConfigValue = SqlLogTransceiverConfigureAssist.GetUseTransmission(
            builder.Configuration
        );

        if (useTransmissionConfigValue.Value)
        {
            var transmissionWayConfigValue = SqlLogTransceiverConfigureAssist.GetTransmissionWay(
                builder.Configuration
            );

            switch (transmissionWayConfigValue.Value)
            {
                case SqlLogTransceiverConfigureAssist.MemoryQueueName:
                    builder.Services.AddSqlLogMemoryQueueConsumer<TSqlLogConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                case SqlLogTransceiverConfigureAssist.RabbitMQName:
                    builder.Services.AddSqlLogRabbitMQConsumer<TSqlLogConsumer>(
                        builder.Configuration,
                        instances
                    );
                    break;

                default:
                    builder.Services.AddSqlLogMemoryQueueConsumer<TSqlLogConsumer>(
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