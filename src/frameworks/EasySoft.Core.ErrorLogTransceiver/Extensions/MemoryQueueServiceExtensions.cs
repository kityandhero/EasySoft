using EasySoft.Core.ErrorLogTransceiver.Assists;
using EasySoft.Core.ErrorLogTransceiver.Consumers;
using EasySoft.Core.ErrorLogTransceiver.Producers;
using EasySoft.Core.Messaging.SlimMessageBus.Extensions;
using EasySoft.UtilityTools.Standard.Interfaces;
using EasySoft.UtilityTools.Standard.Producers;

namespace EasySoft.Core.ErrorLogTransceiver.Extensions;

/// <summary>
/// MemoryQueueServiceExtensions
/// </summary>
internal static class MemoryQueueServiceExtensions
{
    /// <summary>
    /// 声明 "ErrorLog" 子总线的基础配置：连接串。
    /// 生产方服务和消费方服务都必须调用一次，作为子总线的存在前提。
    /// 不声明任何生产者或消费者。
    /// </summary>
    /// <param name="services">服务集</param>
    /// <param name="configuration">配置集合</param>
    internal static IServiceCollection AddErrorLogMemoryQueueCore(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddSlimMessageBus(messageBusBuilder =>
            {
                messageBusBuilder.AddChildBus(
                    ErrorLogTransceiverConfigureAssist.ErrorLogMessageTransceiver,
                    child => { child.WithProviderMemory(); }
                );
            }
        );

        // 出站口暴露给上层基础设施（生产方需要）
        services.AddKeyedOutboundBus(ErrorLogTransceiverConfigureAssist.ErrorLogMessageServiceKey);

        return services;
    }

    /// <summary>
    /// 声明 ErrorLog 的生产者与出站口。
    /// 只在负责发消息的服务中调用，不引用消费者实现。
    /// </summary>
    /// <param name="services">服务集</param>
    /// <param name="configuration">配置集合</param>
    internal static IServiceCollection AddErrorLogMemoryQueueProducer(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddSlimMessageBus(messageBusBuilder =>
            {
                messageBusBuilder.AddChildBus(
                    ErrorLogTransceiverConfigureAssist.ErrorLogMessageTransceiver,
                    child =>
                    {
                        child.Produce<IErrorLogTransitiveMessage>(x => x
                            .Exchange(QueueConfigAssist.GetExchange(configuration), ExchangeType.Direct)
                            .RoutingKeyProvider((_, _) => QueueConfigAssist.GetRoutingKey(configuration))
                        );
                    }
                );
            }
        );

        services.AddSingleton<IErrorLogProducer, ErrorLogProducer>();

        return services;
    }

    /// <summary>
    /// 声明 ErrorLog 的消费者与队列绑定。
    /// 只在负责收消息的服务中调用，引用消费者实现程序集，不引用 MemoryQueueInformationCollector。
    /// </summary>
    /// <param name="services">服务集</param>
    /// <param name="configuration">配置集合</param>
    /// <param name="instances">消费者最大数</param>
    internal static IServiceCollection AddErrorLogMemoryQueueConsumer<TErrorLogConsumer>(
        this IServiceCollection services,
        IConfiguration configuration,
        int instances = 1
    ) where TErrorLogConsumer : BaseErrorLogConsumer
    {
        services.AddSlimMessageBus(mbb =>
            {
                mbb.AddChildBus(
                    ErrorLogTransceiverConfigureAssist.ErrorLogMessageTransceiver,
                    child =>
                    {
                        child.Consume<IErrorLogTransitiveMessage>(x =>
                            {
                                x.Queue(QueueConfigAssist.GetQueue(configuration))
                                    .ExchangeBinding(
                                        QueueConfigAssist.GetExchange(configuration),
                                        QueueConfigAssist.GetRoutingKey(configuration)
                                    )
                                    .WithConsumer<TErrorLogConsumer>()
                                    .Instances(instances); // 消费端限流：单消费者并发数
                            }
                        );
                    }
                );
            }
        );

        services.AddTransient<TErrorLogConsumer>();

        return services;
    }
}