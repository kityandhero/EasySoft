using EasySoft.UtilityTools.Standard.Models;

namespace EasySoft.UtilityTools.Core.Assists;

/// <summary>
/// DescribeExecutableAssist
/// </summary>
public static class DescribeExecutableAssist
{
    /// <summary>
    /// 返回应用入口文件名及其发布形态。
    /// - 框架依赖发布：返回入口程序集 dll 名（如 MyService.dll），FrameworkDependent=true
    /// - 自包含 / 单文件发布：返回当前进程的可执行文件名（如 MyService.exe / MyService），FrameworkDependent=false
    /// </summary>
    public static DataPair<string, bool> DescribeExecutable()
    {
        // Environment.ProcessPath 在 .NET 6+ 下始终非空，是获取"当前进程可执行文件"最可靠的方式。
        // 框架依赖 → dotnet / dotnet.exe；自包含 / 单文件 → 应用自身的 exe。
        var processPath = Environment.ProcessPath
                          ?? throw new InvalidOperationException("Environment.ProcessPath is unavailable.");

        var processFileName = Path.GetFileName(processPath);

        // 判定框架依赖：进程名就是 dotnet 宿主
        var frameworkDependent =
            processFileName.Equals("dotnet", StringComparison.OrdinalIgnoreCase) ||
            processFileName.Equals("dotnet.exe", StringComparison.OrdinalIgnoreCase);

        if (!frameworkDependent)
        {
            // 自包含 / 单文件：入口就是当前进程本身
            return new DataPair<string, bool>
            {
                Data1 = processFileName,
                Data2 = false
            };
        }

        // 框架依赖：入口是 dotnet + 入口程序集 dll
        // 非单文件时 Location 有效；单文件 + 框架依赖不会同时出现，
        // 但为稳健起见仍做兜底。
        var location = Assembly.GetEntryAssembly()?.Location;

        var dllName = !string.IsNullOrEmpty(location)
            ? Path.GetFileName(location)
            : (Assembly.GetEntryAssembly()?.GetName().Name
               ?? AppDomain.CurrentDomain.FriendlyName) + ".dll";

        return new DataPair<string, bool>
        {
            Data1 = dllName,
            Data2 = true
        };
    }
}