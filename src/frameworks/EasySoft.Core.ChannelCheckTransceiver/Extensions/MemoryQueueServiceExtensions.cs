using EasySoft.Core.ChannelCheckTransceiver.Assists;
using EasySoft.Core.ChannelCheckTransceiver.Consumers;
using EasySoft.Core.ChannelCheckTransceiver.Producers;
using EasySoft.Core.Messaging.SlimMessageBus.Extensions;
using EasySoft.UtilityTools.Standard.Interfaces;
using EasySoft.UtilityTools.Standard.Producers;
using SlimMessageBus.Host.Memory;

namespace EasySoft.Core.ChannelCheckTransceiver.Extensions;

/// <summary>
/// MemoryQueueServiceExtensions
/// </summary>
internal static class MemoryQueueServiceExtensions
{
    /// <summary>
    /// 声明 "ChannelCheck" 子总线的基础配置：连接串。
    /// 生产方服务和消费方服务都必须调用一次，作为子总线的存在前提。
    /// 不声明任何生产者或消费者。
    /// </summary>
    /// <param name="services">服务集</param>
    /// <param name="configuration">配置集合</param>
    internal static IServiceCollection AddChannelCheckMemoryQueueCore(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddSlimMessageBus(messageBusBuilder =>
            {
                messageBusBuilder.AddChildBus(
                    ChannelCheckTransceiverConfigureAssist.ChannelCheckMessageTransceiver,
                    child => { child.WithProviderMemory(); }
                );
            }
        );

        // 出站口暴露给上层基础设施（生产方需要）
        services.AddKeyedOutboundBus(ChannelCheckTransceiverConfigureAssist.ChannelCheckMessageServiceKey);

        return services;
    }

    /// <summary>
    /// 声明 ChannelCheck 的生产者与出站口。
    /// 只在负责发消息的服务中调用，不引用消费者实现。
    /// </summary>
    /// <param name="services">服务集</param>
    /// <param name="configuration">配置集合</param>
    internal static IServiceCollection AddChannelCheckMemoryQueueProducer(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddSlimMessageBus(messageBusBuilder =>
            {
                messageBusBuilder.AddChildBus(
                    ChannelCheckTransceiverConfigureAssist.ChannelCheckMessageTransceiver,
                    child =>
                    {
                        child.Produce<IChannelCheckTransitiveMessage>(x => x
                            .Exchange(QueueConfigAssist.GetExchange(configuration), ExchangeType.Direct)
                            .RoutingKeyProvider((_, _) => QueueConfigAssist.GetRoutingKey(configuration))
                        );
                    }
                );
            }
        );

        services.AddSingleton<IChannelCheckProducer, ChannelCheckProducer>();

        return services;
    }

    /// <summary>
    /// 声明 ChannelCheck 的消费者与队列绑定。
    /// 只在负责收消息的服务中调用，引用消费者实现程序集，不引用 MemoryQueueInformationCollector。
    /// </summary>
    /// <param name="services">服务集</param>
    /// <param name="configuration">配置集合</param>
    /// <param name="instances">消费者最大数</param>
    internal static IServiceCollection AddChannelCheckMemoryQueueConsumer<TChannelCheckConsumer>(
        this IServiceCollection services,
        IConfiguration configuration,
        int instances = 1
    ) where TChannelCheckConsumer : BaseChannelCheckConsumer
    {
        services.AddSlimMessageBus(mbb =>
            {
                mbb.AddChildBus(
                    ChannelCheckTransceiverConfigureAssist.ChannelCheckMessageTransceiver,
                    child =>
                    {
                        child.Consume<IChannelCheckTransitiveMessage>(x =>
                            {
                                x.Queue(QueueConfigAssist.GetQueue(configuration))
                                    .ExchangeBinding(
                                        QueueConfigAssist.GetExchange(configuration),
                                        QueueConfigAssist.GetRoutingKey(configuration)
                                    )
                                    .WithConsumer<TChannelCheckConsumer>()
                                    .Instances(instances); // 消费端限流：单消费者并发数
                            }
                        );
                    }
                );
            }
        );

        services.AddTransient<TChannelCheckConsumer>();

        return services;
    }
}