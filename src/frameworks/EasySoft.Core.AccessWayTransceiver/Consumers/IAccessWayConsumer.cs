using EasySoft.UtilityTools.Standard.Interfaces;

namespace EasySoft.Core.AccessWayTransceiver.Consumers;

/// <summary>
/// 错误日志消费器
/// </summary>
public interface IAccessWayConsumer : IConsumer<IAccessWayTransitiveMessage>
{
}