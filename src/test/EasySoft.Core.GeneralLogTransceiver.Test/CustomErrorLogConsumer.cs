using EasySoft.Core.ErrorLogTransceiver.Consumers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Interfaces;

namespace EasySoft.Core.GeneralLogTransceiver.Test;

/// <summary>
/// CustomErrorLogConsumer
/// </summary>
public class CustomErrorLogConsumer : BaseErrorLogConsumer
{
    public override Task OnHandle(IErrorLogTransitiveMessage transitiveMessage, CancellationToken cancellationToken)
    {
        LoggerAssist.Info("Receive " + transitiveMessage.Message);

        return Task.CompletedTask;
    }
}