using System.Net.Sockets;
using EasySoft.Core.Messaging.Abstractions;
using Microsoft.Extensions.Logging;

namespace EasySoft.Core.Messaging.SlimMessageBus.Adapters;

/// <summary>
/// 出站消息总线适配器。直接包装 SlimMessageBus 公开的 <see cref="ICompositeMessageBus"/>。
/// </summary>
internal sealed class MessageBusOutboundAdapter : IOutboundMessageBus
{
    private readonly ILogger<MessageBusOutboundAdapter> _logger;

    /// <summary>
    /// 复合总线实例。公开类型 <c>ICompositeMessageBus</c> 同时实现 <c>IMessageBus</c>。
    /// </summary>
    private readonly IMessageBus _bus;

    /// <summary>
    /// 注入 SlimMessageBus 总线。
    /// </summary>
    /// <param name="logger">日志记录器</param>
    /// <param name="bus">当前隔离单元的 SlimMessageBus 总线。</param>
    public MessageBusOutboundAdapter(
        ILogger<MessageBusOutboundAdapter> logger,
        IMessageBus bus
    )
    {
        _logger = logger;
        _bus = bus;
    }

    private Task PublishCore<TMessage>(
        TMessage message,
        CancellationToken cancellationToken = default
    ) where TMessage : notnull
    {
        return _bus.Publish(message, cancellationToken: cancellationToken);
    }

    /// <inheritdoc />
    public async Task Publish<TMessage>(
        TMessage message,
        CancellationToken cancellationToken = default
    ) where TMessage : notnull
    {
        var retryPolicy = Policy.Handle<SocketException>()
            .Or<PublishMessageBusException>()
            .WaitAndRetryAsync(
                3,
                _ => TimeSpan.FromMilliseconds(300),
                (
                    ex,
                    timespan,
                    retryCount,
                    _
                ) =>
                {
                    _logger.LogError(
                        ex,
                        "发送失败，准备第{RetryCount}次重试，等待{Delay}s | {ErrorMessage}",
                        retryCount,
                        timespan.TotalSeconds,
                        ex.Message
                    );
                }
            );

        await retryPolicy.ExecuteAsync(async () =>
            await PublishCore(message, cancellationToken)
        );
    }

    /// <inheritdoc />
    public Task<TResponse> Send<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken = default
    ) where TRequest : notnull
    {
        return Send<TRequest, TResponse>(
            request,
            null,
            null,
            null,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<TResponse> Send<TRequest, TResponse>(
        TRequest request,
        string path = null,
        IDictionary<string, object> headers = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default
    ) where TRequest : notnull
    {
        return _bus.Send<TResponse, TRequest>(
            request,
            path,
            headers,
            timeout,
            cancellationToken
        );
    }
}