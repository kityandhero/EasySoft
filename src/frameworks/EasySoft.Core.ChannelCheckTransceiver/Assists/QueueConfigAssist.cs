using EasySoft.UtilityTools.Standard.Assists;

namespace EasySoft.Core.ChannelCheckTransceiver.Assists;

/// <summary>
/// QueueConfigAssist
/// </summary>
internal static class QueueConfigAssist
{
    internal static string GetExchange(IConfiguration configuration)
    {
        var prefix = ChannelCheckTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, ChannelCheckTransceiverConfigureAssist.ChannelCheckMessageExchange],
            "."
        );
    }

    internal static string GetRoutingKey(IConfiguration configuration)
    {
        var prefix = ChannelCheckTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, ChannelCheckTransceiverConfigureAssist.ChannelCheckMessageRoutingKey],
            "."
        );
    }

    internal static string GetQueue(IConfiguration configuration)
    {
        var prefix = ChannelCheckTransceiverConfigureAssist.GetPrefix(configuration).Value;

        return StringAssist.Join(
            [prefix, ChannelCheckTransceiverConfigureAssist.ChannelCheckMessageQueue],
            "."
        );
    }
}