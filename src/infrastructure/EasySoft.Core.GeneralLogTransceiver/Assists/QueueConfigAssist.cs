using EasySoft.UtilityTools.Standard.Assists;

namespace EasySoft.Core.GeneralLogTransceiver.Assists;

/// <summary>
/// QueueConfigAssist
/// </summary>
internal static class QueueConfigAssist
{
    internal static string GetExchange(IConfiguration configuration)
    {
        var prefix = GeneralLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, GeneralLogTransceiverConfigureAssist.GeneralLogMessageExchange],
            "."
        );
    }

    internal static string GetRoutingKey(IConfiguration configuration)
    {
        var prefix = GeneralLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, GeneralLogTransceiverConfigureAssist.GeneralLogMessageRoutingKey],
            "."
        );
    }

    internal static string GetQueue(IConfiguration configuration)
    {
        var prefix = GeneralLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, GeneralLogTransceiverConfigureAssist.GeneralLogMessageQueue],
            "."
        );
    }
}