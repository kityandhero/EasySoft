using EasySoft.UtilityTools.Standard.Assists;

namespace EasySoft.Core.ErrorLogTransceiver.Assists;

/// <summary>
/// QueueConfigAssist
/// </summary>
internal static class QueueConfigAssist
{
    internal static string GetExchange(IConfiguration configuration)
    {
        var prefix = ErrorLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, ErrorLogTransceiverConfigureAssist.ErrorLogMessageExchange],
            "."
        );
    }

    internal static string GetRoutingKey(IConfiguration configuration)
    {
        var prefix = ErrorLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, ErrorLogTransceiverConfigureAssist.ErrorLogMessageRoutingKey],
            "."
        );
    }

    internal static string GetQueue(IConfiguration configuration)
    {
        var prefix = ErrorLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, ErrorLogTransceiverConfigureAssist.ErrorLogMessageQueue],
            "."
        );
    }
}