using EasySoft.Core.AccessWayTransceiver.Consumers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Interfaces;

namespace EasySoft.Core.AccessWaySchedulerHandler.Consumers;

public class HyperAccessWayConsumer : BaseAccessWayConsumer
{
    public override Task OnHandle(IAccessWayTransitiveMessage transitiveMessage, CancellationToken cancellationToken)
    {
        LoggerAssist.Info("Receive " + transitiveMessage.GuidTag);

        return Task.CompletedTask;
    }
}