using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.Collector;
using EasySoft.UtilityTools.Standard.Enums;
using EasySoft.UtilityTools.Standard.Messages;

namespace EasySoft.Core.Hosting.Scheduler.Kernel.Assists;

internal static class LogAssist
{
    internal static void LogStartInfo()
    {
        var channel = ChannelAssist.GetCurrentChannel();

        var message = StringAssist.MergeWithArrow(
            "启动应用",
            channel.Name
        );

        var o = new GeneralLogTransitiveMessage
        {
            Message = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}",
            MessageType = (int)GeneralLogType.Common
        };

        var generalLogLocalRecorder = ServiceProviderAssist.GetProvider().GetRequiredService<IGeneralLogCollector>();

        generalLogLocalRecorder.Publish(o);

        LogConfigInfo();
    }

    private static void LogConfigInfo()
    {
        var channel = ChannelAssist.GetCurrentChannel();

        var message = StringAssist.MergeWithArrow(
            "配置渠道",
            channel.Name,
            channel.Description
        );

        var o = new GeneralLogTransitiveMessage
        {
            Message = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}.",
            MessageType = (int)GeneralLogType.Common
        };

        var generalLogLocalRecorder = ServiceProviderAssist.GetProvider().GetRequiredService<IGeneralLogCollector>();

        generalLogLocalRecorder.Publish(o);
    }

    internal static void LogStopInfo()
    {
        var channel = ChannelAssist.GetCurrentChannel();

        var message = StringAssist.MergeWithArrow(
            "即将停止",
            channel.Name
        );

        var o = new GeneralLogTransitiveMessage
        {
            Message = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}",
            MessageType = (int)GeneralLogType.Common
        };

        var generalLogLocalRecorder = ServiceProviderAssist.GetProvider().GetRequiredService<IGeneralLogCollector>();

        generalLogLocalRecorder.Publish(o);
    }
}