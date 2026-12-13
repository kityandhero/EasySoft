using EasySoft.Core.RabbitMQ.Channels;
using EasySoft.Core.RabbitMQ.Connections;
using EasySoft.Core.RabbitMQ.Producers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Extensions;

namespace EasySoft.Core.RabbitMQ.Extensions.DependencyInjection.ExtensionMethods;

public static class HostApplicationBuilderExtension
{
    private const string UniqueIdentifierAddAdvanceRabbitMQ = "92e551026378474f87bf8e37eac42d5d";

    internal static IHostApplicationBuilder AddAdvanceRabbitMQ(
        this IHostApplicationBuilder builder,
        string clientProvidedName,
        string hostName,
        string virtualHost,
        string userName,
        string password,
        int port,
        long connectionTimeout
    )
    {
        if (builder.HasRegistered(UniqueIdentifierAddAdvanceRabbitMQ))
        {
            return builder;
        }

        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(AddAdvanceRabbitMQ)}."
        );

        builder.Services.AddSingleton<IConnectionFactory>(sp =>
            {
                var factory = new ConnectionFactory
                {
                    ClientProvidedName = clientProvidedName,
                    HostName = hostName,
                    VirtualHost = virtualHost,
                    UserName = userName,
                    Password = password,
                    Port = port,

                    //Rabbitmq集群必需加这两个参数
                    AutomaticRecoveryEnabled = true,

                    //TopologyRecoveryEnabled=true

                    RequestedConnectionTimeout = new TimeSpan(connectionTimeout)
                };

                return factory;
            }
        );

        // 注册连接HostedService，同时暴露IRabbitMqConnection
        builder.Services.AddSingleton<IAdvanceConnection, AdvanceConnection>();
        builder.Services.AddHostedService(serviceProvider => serviceProvider.GetRequiredService<AdvanceConnection>());

        // 通道池单例
        builder.Services.AddSingleton(serviceProvider =>
            {
                var connWrapper = serviceProvider.GetRequiredService<IAdvanceConnection>();
                var logger = serviceProvider.GetRequiredService<ILogger<AdvanceChannelPool>>();

                return new AdvanceChannelPool(
                    connWrapper,
                    logger,
                    8,
                    true,
                    true
                );
            }
        );

        // 生产者
        builder.Services.AddSingleton<BaseAdvanceProducer>();

        return builder;
    }
}