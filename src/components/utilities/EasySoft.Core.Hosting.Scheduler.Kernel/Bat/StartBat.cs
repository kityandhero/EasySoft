using EasySoft.UtilityTools.Standard.Extensions;

namespace EasySoft.Core.Hosting.Scheduler.Kernel.Bat;

public static class StartBat
{
    public static void CreateFile(string serviceName)
    {
        var contentBuilder = new StringBuilder();

        contentBuilder.AppendLine("@echo off");
        contentBuilder.AppendLine("请确保使用管理员账户运行");
        contentBuilder.AppendLine("echo 正在启动服务，请稍后...");
        contentBuilder.AppendLine($@"Net Start {serviceName}");
        contentBuilder.AppendLine("pause");

        var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var filePath = $"{dir}\\StartService.bat";

        filePath.WriteFile(contentBuilder.ToString(), Encoding.Default);
    }
}