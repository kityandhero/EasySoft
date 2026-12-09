using EasySoft.Core.ErrorLogTransceiver.Consumers;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Interfaces;

namespace EasySoft.Core.GeneralLogTransceiver.Test;

/// <summary>
/// ErrorLogConsumer
/// </summary>
public class ErrorLogConsumer : BaseErrorLogConsumer
{
    public override Task OnHandle(IErrorLogTransitiveMessage transitiveMessage, CancellationToken cancellationToken)
    {
        LoggerAssist.Info("Receive " + transitiveMessage.Message);

        return Task.CompletedTask;
    }
}