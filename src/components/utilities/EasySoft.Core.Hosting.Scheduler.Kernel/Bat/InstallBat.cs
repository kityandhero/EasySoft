using EasySoft.Core.Hosting.Scheduler.Kernel.Assists;
using EasySoft.UtilityTools.Standard.Extensions;

namespace EasySoft.Core.Hosting.Scheduler.Kernel.Bat;

public static class InstallBat
{
    public static void CreateFile(
        IConfiguration configuration,
        string execName,
        string serviceName
    )
    {
        var installPrefixConfigValue = HostingSchedulerConfigureAssist.GetInstallPrefix(configuration);

        var prefixServiceName = (string.IsNullOrWhiteSpace(installPrefixConfigValue.Value)
                                    ? ""
                                    : $"{installPrefixConfigValue.Value}-")
                                + serviceName;

        var contentBuilder = new StringBuilder();

        contentBuilder.AppendLine("@echo off");
        contentBuilder.AppendLine("echo 请确保使用管理员账户运行");
        contentBuilder.AppendLine("::进入当前目录，解决在管理员模式下的路径问题");
        contentBuilder.AppendLine("cd /d %~dp0");
        contentBuilder.AppendLine("set MY_HOME=%cd%");
        contentBuilder.AppendLine("echo 当前路径  %MY_HOME%");
        contentBuilder.AppendLine("echo 开始安装服务，请稍后...");
        contentBuilder.AppendLine("echo 当前盘符和路径：%cd%");
        contentBuilder.AppendLine(
            $@"%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\installUtil.exe %MY_HOME%\{execName} -s"
        );
        contentBuilder.AppendLine($"Net Start {prefixServiceName}");
        contentBuilder.AppendLine($"sc config {prefixServiceName} start= auto");
        contentBuilder.AppendLine("pause");

        var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var filePath = $"{dir}\\InstallService.bat";

        filePath.WriteFile(contentBuilder.ToString(), Encoding.Default);
    }
}