using EasySoft.UtilityTools.Standard.Assists;

namespace EasySoft.Core.AccessWayTransceiver.Assists;

/// <summary>
/// QueueConfigAssist
/// </summary>
internal static class QueueConfigAssist
{
    internal static string GetExchange(IConfiguration configuration)
    {
        var prefixConfigValue = AccessWayTransceiverConfigureAssist.GetPrefix(configuration);

        return StringAssist.Join(
            [prefixConfigValue.Value, AccessWayTransceiverConfigureAssist.AccessWayMessageExchange],
            "."
        );
    }

    internal static string GetRoutingKey(IConfiguration configuration)
    {
        var prefixConfigValue = AccessWayTransceiverConfigureAssist.GetPrefix(configuration);

        return StringAssist.Join(
            [prefixConfigValue.Value, AccessWayTransceiverConfigureAssist.AccessWayMessageRoutingKey],
            "."
        );
    }

    internal static string GetQueue(IConfiguration configuration)
    {
        var prefixConfigValue = AccessWayTransceiverConfigureAssist.GetPrefix(configuration);

        return StringAssist.Join(
            [prefixConfigValue.Value, AccessWayTransceiverConfigureAssist.AccessWayMessageQueue],
            "."
        );
    }
}