using EasySoft.UtilityTools.Standard.Extensions;

namespace EasySoft.Core.Hosting.Scheduler.Kernel.Bat;

public static class UninstallBat
{
    public static void CreateFile(string execName)
    {
        var contentBuilder = new StringBuilder();

        contentBuilder.AppendLine("@echo off");
        contentBuilder.AppendLine("请确保使用管理员账户运行");
        contentBuilder.AppendLine("::进入当前目录，解决在管理员模式下的路径问题");
        contentBuilder.AppendLine("cd /d %~dp0");
        contentBuilder.AppendLine("set MY_HOME=%cd%");
        contentBuilder.AppendLine("echo 当前路径  %MY_HOME%");
        contentBuilder.AppendLine("echo 开始卸载服务，请稍后...");
        contentBuilder.AppendLine(
            $@"%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\installutil.exe /u %MY_HOME%\{execName}"
        );
        contentBuilder.AppendLine("pause");

        var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var filePath = $"{dir}\\UninstallService.bat";

        filePath.WriteFile(contentBuilder.ToString(), Encoding.ASCII);
    }
}