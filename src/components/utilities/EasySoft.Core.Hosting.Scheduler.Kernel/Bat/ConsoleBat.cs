using EasySoft.UtilityTools.Standard.Extensions;

namespace EasySoft.Core.Hosting.Scheduler.Kernel.Bat;

public static class ConsoleBat
{
    public static void CreateFile(string execName)
    {
        var contentBuilder = new StringBuilder();

        contentBuilder.AppendLine("@echo off");
        contentBuilder.AppendLine($@"{execName} console");
        contentBuilder.AppendLine("pause");

        var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var filePath = $"{dir}\\StartConsole.bat";

        filePath.WriteFile(contentBuilder.ToString(), Encoding.Default);
    }
}