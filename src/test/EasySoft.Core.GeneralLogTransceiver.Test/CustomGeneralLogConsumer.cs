using EasySoft.Core.GeneralLogTransceiver.Consumers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Interfaces;

namespace EasySoft.Core.GeneralLogTransceiver.Test;

public class CustomGeneralLogConsumer : BaseGeneralLogConsumer
{
    public override Task OnHandle(IGeneralLogTransitiveMessage transitiveMessage, CancellationToken cancellationToken)
    {
        LoggerAssist.Info("Receive " + transitiveMessage.Message);

        return Task.CompletedTask;
    }
}