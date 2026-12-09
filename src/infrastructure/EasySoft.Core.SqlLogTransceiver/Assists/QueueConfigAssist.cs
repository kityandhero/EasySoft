using EasySoft.UtilityTools.Standard.Assists;

namespace EasySoft.Core.SqlLogTransceiver.Assists;

/// <summary>
/// QueueConfigAssist
/// </summary>
internal static class QueueConfigAssist
{
    internal static string GetExchange(IConfiguration configuration)
    {
        var prefix = SqlLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, SqlLogTransceiverConfigureAssist.SqlLogMessageExchange],
            "."
        );
    }

    internal static string GetRoutingKey(IConfiguration configuration)
    {
        var prefix = SqlLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, SqlLogTransceiverConfigureAssist.SqlLogMessageRoutingKey],
            "."
        );
    }

    internal static string GetQueue(IConfiguration configuration)
    {
        var prefix = SqlLogTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, SqlLogTransceiverConfigureAssist.SqlLogMessageQueue],
            "."
        );
    }
}